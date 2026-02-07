import os
from typing import List
import tensorflow as tf
import logging
os.environ['TF_ENABLE_ONEDNN_OPTS'] = '0'
logging.getLogger('tensorflow').setLevel(logging.ERROR)

from fastapi import FastAPI, UploadFile, File, HTTPException, Depends
from fastapi.security import OAuth2PasswordRequestForm
from sqlalchemy.orm import Session
from sqlalchemy import func
from PIL import Image
import smtplib
from email.message import EmailMessage
import numpy as np
from tensorflow.keras.models import load_model
from datetime import datetime
from math import asin, degrees, radians, sin, cos, sqrt, atan2
from models import User, Classification, DropOffLocation
from schemas import  DropOffLocationWithDistance, UserCreate, UserResponse, ClassificationResponse, WasteSystemInfo, Token, UserLocation
from database import get_db
from auth import get_current_user, create_access_token, get_password_hash, verify_password, create_reset_token, verify_reset_token
from logging_config import setup_logging

logger = setup_logging()

app = FastAPI(title="Recycle Smart App Backend", version="1.0.0")
model = load_model("waste_classifier.h5")

def calculate_distance(lat1: float, lon1: float, lat2: float, lon2: float) -> float:
    R = 6371
    lat1, lon1, lat2, lon2 = map(radians, [lat1, lon1, lat2, lon2])
    dlat = lat2 - lat1
    dlon = lon2 - lon1
    a = sin(dlat / 2) ** 2 + cos(lat1) * cos(lat2) * sin(dlon / 2) ** 2
    c = 2 * atan2(sqrt(a), sqrt(1 - a))
    return R * c

@app.on_event("startup")
async def startup_event():
    logger.info("Starting Recycle Smart App Backend")

@app.post("/register", response_model=dict)
async def register(user: UserCreate, db: Session = Depends(get_db)):
    try:
        db_user = db.query(User).filter(User.email == user.email).first()
        if db_user:
            logger.warning(f"Registration attempt with existing email: {user.email}")
            raise HTTPException(status_code=400, detail="Email already registered")
        hashed_password = get_password_hash(user.password)
        new_user = User(email=user.email, name=user.name, hashed_password=hashed_password)
        db.add(new_user)
        db.commit()
        logger.info(f"User registered successfully: {user.email}")
        return {"message": "User registered successfully"}
    except Exception as e:
        logger.error(f"Registration failed: {str(e)}")
        raise HTTPException(status_code=500, detail="Internal server error")

@app.post("/login", response_model=Token)
async def login(form_data: OAuth2PasswordRequestForm = Depends(), db: Session = Depends(get_db)):
    try:
        user = db.query(User).filter(User.email == form_data.username).first()
        if not user or not verify_password(form_data.password, user.hashed_password):
            logger.warning(f"Failed login attempt for email: {form_data.username}")
            raise HTTPException(status_code=401, detail="Invalid credentials")
        access_token = create_access_token({"sub": user.email})
        logger.info(f"User logged in successfully: {form_data.username}")
        return {"access_token": access_token, "token_type": "bearer"}
    except Exception as e:
        logger.error(f"Login failed: {str(e)}")
        raise HTTPException(status_code=500, detail="Internal server error")

# @app.post("/password-reset-request", response_model=dict)
# async def password_reset_request(email: str, db: Session = Depends(get_db)):
#     try:
#         user = db.query(User).filter(User.email == email).first()
#         if not user:
#             logger.warning(f"Password reset requested for non-existent email: {email}")
#             raise HTTPException(status_code=404, detail="Email not found")
#         reset_token = create_reset_token({"sub": user.email})
#         # Simulate email sending (replace with actual SMTP service)
#         logger.info(f"Password reset token for {email}: {reset_token}")
#         return {"message": "Password reset token sent to your email"}
#     except Exception as e:
#         logger.error(f"Password reset request failed: {str(e)}")
#         raise HTTPException(status_code=500, detail="Internal server error")
# Email configuration from .env
MAIL_HOST = os.getenv("MAIL_HOST")
MAIL_PORT = int(os.getenv("MAIL_PORT"))
MAIL_USERNAME = os.getenv("MAIL_USERNAME")
MAIL_PASSWORD = os.getenv("MAIL_PASSWORD")
MAIL_FROM = os.getenv("MAIL_FROM")  # Customize this sender email
APP_NAME = os.getenv("APP_NAME")

def send_reset_email(to_email: str, reset_token: str, user_name: str):
    """
    Send a password reset email to the specified email address with the reset token.
    
    Args:
        to_email (str): The recipient's email address.
        reset_token (str): The password reset token to include in the email.
    """
    try:
        # Compose the email
        msg = EmailMessage()
        msg["From"] = MAIL_FROM
        msg["To"] = to_email
        msg["Subject"] = "Password Reset Request"
        msg.set_content(f"""
        Hello {user_name},

        You have requested a password reset. Use the token below to reset your password:

        Token: {reset_token}

        If you didn’t request this, please ignore this email.

        Regards,
        {APP_NAME}
        """)

        # Connect to the SMTP server and send the email
        with smtplib.SMTP(MAIL_HOST, MAIL_PORT) as server:
            server.starttls()  # Enable TLS
            server.login(MAIL_USERNAME, MAIL_PASSWORD)
            server.send_message(msg)

        print(f"Password reset email sent to {to_email}")  # Replace with proper logging if needed

    except Exception as e:
        print(f"Failed to send email: {str(e)}")  # Replace with proper logging
        raise HTTPException(status_code=500, detail="Failed to send reset email")

@app.post("/password-reset-request", response_model=dict)
async def password_reset_request(email: str, db: Session = Depends(get_db)):
    """
    Handle password reset requests by sending a reset token to the user's email.
    
    Args:
        email (str): The email address of the user requesting a reset.
        db (Session): Database session dependency.
    
    Returns:
        dict: Confirmation message.
    """
    # Check if the user exists
    user = db.query(User).filter(User.email == email).first()
    if not user:
        raise HTTPException(status_code=404, detail="Email not found")

    # Generate a reset token (assuming create_reset_token is defined)
    reset_token = create_reset_token({"sub": user.email})

    # Send the reset email
    send_reset_email(user.email, reset_token, user.name)

    return {"message": "Password reset token sent to your email"}

@app.post("/password-reset", response_model=dict)
async def password_reset(token: str, new_password: str, db: Session = Depends(get_db)):
    try:
        email = verify_reset_token(token)
        if not email:
            logger.warning("Invalid or expired password reset token")
            raise HTTPException(status_code=400, detail="Invalid or expired token")
        user = db.query(User).filter(User.email == email).first()
        if not user:
            logger.warning(f"Password reset attempted for non-existent email: {email}")
            raise HTTPException(status_code=404, detail="User not found")
        user.hashed_password = get_password_hash(new_password)
        db.commit()
        logger.info(f"Password reset successfully for {email}")
        return {"message": "Password reset successfully"}
    except Exception as e:
        logger.error(f"Password reset failed: {str(e)}")
        raise HTTPException(status_code=500, detail="Internal server error")

@app.get("/user", response_model=UserResponse)
async def get_user(user: User = Depends(get_current_user)):
    logger.info(f"User profile accessed: {user.email}")
    return UserResponse(name=user.name)
@app.post("/classify", response_model=ClassificationResponse)
async def classify_waste(file: UploadFile = File(...), user: User = Depends(get_current_user), db: Session = Depends(get_db)):
    logger.info(f"Received classify request from user: {user.email}")
    logger.info(f"File object received by FastAPI: {file}")

    if file:
        logger.info(f"File filename: {file.filename}")
        logger.info(f"File content_type: {file.content_type}")
        try:
            # Read a small chunk to confirm content is available
            first_bytes = await file.read(100)
            logger.info(f"Successfully read first 100 bytes from file: {first_bytes[:20]}...") # Print a snippet
            await file.seek(0) # Seek back to beginning for the next read
        except Exception as e:
            logger.error(f"Error reading file content in FastAPI: {e}")
            raise HTTPException(status_code=500, detail=f"Failed to read uploaded file: {e}")
    else:
        logger.error("File object is None in classify_waste endpoint.")
        raise HTTPException(status_code=422, detail="No file was uploaded or file is invalid.")

    try:
        if not file.content_type.startswith("image/"):
            logger.warning(f"Invalid file type uploaded by user: {user.email}")
            raise HTTPException(status_code=400, detail="Only image files are allowed")

        os.makedirs("uploads", exist_ok=True)
        image_path = f"uploads/{user.id}_{datetime.utcnow().timestamp()}.jpg"
        with open(image_path, "wb") as f:
            f.write(await file.read())

        image = Image.open(image_path).resize((224, 224))
        image_array = np.array(image)
        image_array= tf.keras.applications.efficientnet.preprocess_input(image_array)
        image_array = np.expand_dims(image_array, axis=0)
        prediction = model.predict(image_array)
        waste_type = map_prediction_to_label(prediction)

        classification = Classification(user_id=user.id, waste_type=waste_type, image_path=image_path)
        db.add(classification)
        db.commit()
        db.refresh(classification)

        logger.info(f"Waste classified successfully: {waste_type} by user: {user.email}")
        return ClassificationResponse(
            id=classification.id,
            waste_type=waste_type,
            timestamp=classification.timestamp
            )
    except HTTPException as e:
        logger.warning(f"Classification failed: {e.detail}")
        raise
    except Exception as e:
        logger.error(f"Classification error: {str(e)}")
        raise HTTPException(status_code=500, detail=f"Classification failed: {str(e)}")

# @app.post("/classify", response_model=ClassificationResponse)
# async def classify_waste(file: UploadFile = File(...), user: User = Depends(get_current_user), db: Session = Depends(get_db)):
#     try:
#         if not file.content_type.startswith("image/"):
#             logger.warning(f"Invalid file type uploaded by user: {user.email}")
#             raise HTTPException(status_code=400, detail="Only image files are allowed")
        
#         os.makedirs("uploads", exist_ok=True)
#         image_path = f"uploads/{user.id}_{datetime.utcnow().timestamp()}.jpg"
#         with open(image_path, "wb") as f:
#             f.write(await file.read())

#         image = Image.open(image_path).resize((224, 224))
#         image_array = np.array(image)
#         image_array= tf.keras.applications.efficientnet.preprocess_input(image_array)
#         image_array = np.expand_dims(image_array, axis=0)
#         prediction = model.predict(image_array)
#         waste_type = map_prediction_to_label(prediction)

#         classification = Classification(user_id=user.id, waste_type=waste_type, image_path=image_path)
#         db.add(classification)
#         db.commit()
#         db.refresh(classification)

#         logger.info(f"Waste classified successfully: {waste_type} by user: {user.email}")
#         return ClassificationResponse(
#             id=classification.id,
#             waste_type=waste_type, 
#             timestamp=classification.timestamp
#             )
#     except HTTPException as e:
#         logger.warning(f"Classification failed: {e.detail}")
#         raise
#     except Exception as e:
#         logger.error(f"Classification error: {str(e)}")
#         raise HTTPException(status_code=500, detail=f"Classification failed: {str(e)}")
# @app.post("/classify", response_model=ClassificationResponse)
# async def classify_waste(
#     file: UploadFile = File(...),
#     user: User = Depends(get_current_user),
#     db: Session = Depends(get_db)
# ):
#     try:
#         if not file.content_type.startswith("image/"):
#             logger.warning(f"Invalid file type uploaded by user: {user.email}")
#             raise HTTPException(status_code=400, detail="Only image files are allowed")
        
#         os.makedirs("uploads", exist_ok=True)
#         image_path = f"uploads/{user.id}_{datetime.utcnow().timestamp()}.jpg"
#         with open(image_path, "wb") as f:
#             f.write(await file.read())

#         image = Image.open(image_path).resize((224, 224))
#         image_array = np.array(image) / 255.0
#         image_array = np.expand_dims(image_array, axis=0)
#         prediction = model.predict(image_array)
#         waste_type = map_prediction_to_label(prediction)

#         classification = Classification(
#             user_id=user.id,
#             waste_type=waste_type,
#             image_path=image_path
#         )
#         db.add(classification)
#         db.commit()
#         db.refresh(classification)

#         logger.info(f"Waste classified successfully: {waste_type} by user: {user.email}")
#         return ClassificationResponse(
#             calssification_id= classification.id,
#             waste_type=classification.waste_type,
#             timestamp=classification.timestamp
#         )
#     except HTTPException as e:
#         logger.warning(f"Classification failed: {e.detail}")
#         raise
#     except Exception as e:
#         logger.error(f"Classification error: {str(e)}")
#         raise HTTPException(status_code=500, detail=f"Classification failed: {str(e)}")

@app.patch("/classifications/{classification_id}", response_model=ClassificationResponse)
async def dispose_waste(
    classification_id: int,
    weight: float,
    user: User = Depends(get_current_user),
    db: Session = Depends(get_db)
):
    try:
        classification = db.query(Classification).filter(
            Classification.id == classification_id,
            Classification.user_id == user.id
        ).first()
        if not classification:
            logger.warning(f"Classification {classification_id} not found for user: {user.email}")
            raise HTTPException(status_code=404, detail="Classification not found")
        if classification.disposed_at is not None:
            logger.warning(f"Attempt to dispose already disposed waste: {classification_id}")
            raise HTTPException(status_code=400, detail="Waste already disposed")
        
        classification.weight = weight
        classification.disposed_at = datetime.utcnow()
        db.commit()
        db.refresh(classification)
        logger.info(f"Waste disposed successfully: {classification_id} by user: {user.email}")
        return ClassificationResponse(
            id=classification.id,
            waste_type=classification.waste_type,
            timestamp=classification.timestamp,
            weight=classification.weight,
            disposed_at=classification.disposed_at
        )
    except HTTPException as e:
        logger.warning(f"Disposal failed: {e.detail}")
        raise
    except Exception as e:
        logger.error(f"Disposal error: {str(e)}")
        raise HTTPException(status_code=500, detail="Internal server error")

# @app.get("/user/impact")
# async def get_user_impact(user: User = Depends(get_current_user), db: Session = Depends(get_db)):
#     try:
#         total_weight = db.query(func.sum(Classification.weight)).filter(
#             Classification.user_id == user.id,
#             Classification.disposed_at != None
#         ).scalar() or 0.0
        
#         impact_by_type = db.query(
#             Classification.waste_type,
#             func.sum(Classification.weight).label("total_weight")
#         ).filter(
#             Classification.user_id == user.id,
#             Classification.disposed_at != None
#         ).group_by(Classification.waste_type).all()
        
#         impact = {
#             "total_weight": total_weight,
#             "by_type": [
#                 {"waste_type": wt, "total_weight": tw}
#                 for wt, tw in impact_by_type
#             ]
#         }
#         logger.info(f"Impact retrieved for user: {user.email}")
#         return impact
#     except Exception as e:
#         logger.error(f"Impact retrieval error: {str(e)}")
#         raise HTTPException(status_code=500, detail="Internal server error")

@app.get("/user/impact")
async def get_user_impact(user: User = Depends(get_current_user), db: Session = Depends(get_db)):
    try:
        total_weight = db.query(func.sum(Classification.weight)).filter(
            Classification.user_id == user.id,
            Classification.disposed_at != None
        ).scalar() or 0.0
        
        impact_by_type = db.query(
            Classification.waste_type,
            func.sum(Classification.weight).label("total_weight")
        ).filter(
            Classification.user_id == user.id,
            Classification.disposed_at != None
        ).group_by(Classification.waste_type).all()
        
        impact = {
            "total_weight": float(total_weight),
            "by_type": [
                {
                    "waste_type": wt,
                    "total_weight": float(tw or 0.0)
                }
                for wt, tw in impact_by_type
            ]
        }
        logger.info(f"Impact retrieved for user: {user.email}")
        return impact
    except Exception as e:
        logger.error(f"Impact retrieval error: {str(e)}")
        raise HTTPException(status_code=500, detail="Internal server error")


    
@app.get("/user/history", response_model=List[ClassificationResponse])
async def get_classification_history(
    user: User = Depends(get_current_user),
    db: Session = Depends(get_db)
):
    """
    Retrieve the classification history for the authenticated user.
    """
    try:
        history = db.query(Classification).filter(
            Classification.user_id == user.id
        ).order_by(Classification.timestamp.desc()).all()

        logger.info(f"Classification history retrieved for user: {user.email}")

        return [
            ClassificationResponse(
                id=item.id,
                waste_type=item.waste_type,
                timestamp=item.timestamp,
                weight=item.weight,
                disposed_at=item.disposed_at
            )
            for item in history
        ]
    except Exception as e:
        logger.error(f"Error retrieving classification history for user {user.email}: {str(e)}")
        raise HTTPException(status_code=500, detail="Internal server error")

@app.post("/waste-system/{waste_type}", response_model=WasteSystemInfo)
async def get_waste_system_info(waste_type: str, user_location: UserLocation, user: User = Depends(get_current_user), db: Session = Depends(get_db)):
    try:
        locations = db.query(DropOffLocation).filter(DropOffLocation.waste_type == waste_type).all()
        if not locations:
            logger.warning(f"No drop-off locations found for waste type: {waste_type}")
            raise HTTPException(status_code=404, detail="No drop-off locations found for this waste type")

        closest_location = None
        min_distance = float('inf')
        for location in locations:
            distance = calculate_distance(
                user_location.latitude, user_location.longitude,
                location.latitude, location.longitude
            )
            if distance < min_distance:
                min_distance = distance
                closest_location = location

        if min_distance > 5:
            logger.info(f"No drop-off location within 5 km for waste type: {waste_type}, user at ({user_location.latitude}, {user_location.longitude})")
            raise HTTPException(
                status_code=404,
                detail="No drop-off location found in your area, please contact local providers"
            )

        disposal_instructions = {
            "Plastic": "Place in blue recycling bin.",
            "Organic": "Place in green compost bin.",
            "Paper": "Place in yellow recycling bin.",
            "Glass": "Place in green glass bin.",
            "Metal": "Place in gray metal bin.",
            "Trash": "Place in black landfill bin."
        }.get(waste_type, "Follow local recycling guidelines.")

        logger.info(f"Closest drop-off location found for {waste_type} at {closest_location.location_name}, distance: {min_distance:.2f} km")
        return WasteSystemInfo(
            waste_type=waste_type,
            disposal_instructions=disposal_instructions,
            pickup_schedule=closest_location.pickup_schedule,
            location_name=closest_location.location_name,
            address=closest_location.address,
            latitude=closest_location.latitude,
            longitude=closest_location.longitude
        )
    except HTTPException as e:
        logger.warning(f"Waste system info failed: {e.detail}")
        raise
    except Exception as e:
        logger.error(f"Waste system info error: {str(e)}")
        raise HTTPException(status_code=500, detail="Internal server error")

# You can customize these instructions as needed.
DISPOSAL_INSTRUCTIONS = {
    "Plastic": "Place in blue recycling bin. Ensure it is clean and dry.",
    "Organic": "Place in green compost bin. No plastic bags.",
    "Paper": "Place in yellow recycling bin. Keep dry and unfolded if possible.",
    "Glass": "Place in green glass bin. Rinse clean, labels can remain.",
    "Metal": "Place in gray metal bin. Empty and rinse cans.",
    "Trash": "Place in black landfill bin. Non-recyclable, non-compostable waste."
}

def get_bounding_box(latitude: float, longitude: float, radius_km: float):
    """
    Calculates an approximate bounding box (min/max lat/lon) for a given center
    point and radius in kilometers. This is used for initial database filtering.
    """
    # Earth's radius in kilometers
    R = 6371

    # Angular distance in radians
    ang_dist = radius_km / R

    # Calculate min/max latitude
    lat_rad = radians(latitude)
    min_lat = degrees(lat_rad - ang_dist)
    max_lat = degrees(lat_rad + ang_dist)

    # Calculate min/max longitude
    delta_lon = degrees(asin(sin(ang_dist) / cos(lat_rad))) if cos(lat_rad) != 0 else 0
    min_lon = longitude - delta_lon
    max_lon = longitude + delta_lon

    # Handle longitude wrap-around
    min_lon = (min_lon + 180) % 360 - 180
    max_lon = (max_lon + 180) % 360 - 180

    return {
        "min_lat": min_lat,
        "max_lat": max_lat,
        "min_lon": min_lon,
        "max_lon": max_lon
    }
@app.get("/drop-off-points", response_model=List[DropOffLocationWithDistance])
async def get_all_drop_off_points(
    user_location: UserLocation = Depends(), # Expects query parameters for latitude and longitude
    user: User = Depends(get_current_user), # Ensures only authenticated users can access
    db: Session = Depends(get_db)
):
    """
    Retrieves all waste drop-off locations within a 5 km radius of the user's
    location, providing disposal instructions for each waste type.
    Results are sorted by distance from the user (lowest to highest).
    Optimized to use a bounding box for initial database filtering.
    """
    logger.info(f"Received request for all drop-off points from user: {user.email} at "
                f"lat: {user_location.latitude}, lon: {user_location.longitude}")
    
    # Define the search radius
    search_radius_km = 5.0

    try:
        # Calculate the bounding box for the user's location
        bbox = get_bounding_box(
            user_location.latitude,
            user_location.longitude,
            search_radius_km
        )

        logger.info(f"Calculated bounding box: {bbox}")

        # Fetch potential locations from the database using the bounding box
        # This significantly reduces the number of records retrieved
        potential_locations = db.query(DropOffLocation).filter(
            DropOffLocation.latitude >= bbox["min_lat"],
            DropOffLocation.latitude <= bbox["max_lat"],
            DropOffLocation.longitude >= bbox["min_lon"],
            DropOffLocation.longitude <= bbox["max_lon"]
        ).limit(100).all()

        nearby_drop_off_points: List[DropOffLocationWithDistance] = []
        
        # Iterate through each potential location to calculate exact distance and filter
        for location in potential_locations:
            distance = calculate_distance(
                user_location.latitude, user_location.longitude,
                location.latitude, location.longitude
            )

            # Only include locations within the precise 5 km radius
            if distance <= search_radius_km:
                # Get specific disposal instructions for the waste type
                disposal_instruction = DISPOSAL_INSTRUCTIONS.get(
                    location.waste_type,
                    "Follow local recycling guidelines for this waste type."
                )

                # Create an instance of the response model for this location
                nearby_drop_off_points.append(
                    DropOffLocationWithDistance(
                        waste_type=location.waste_type,
                        disposal_instructions=disposal_instruction,
                        pickup_schedule=location.pickup_schedule,
                        location_name=location.location_name,
                        address=location.address,
                        latitude=location.latitude,
                        longitude=location.longitude,
                        distance=distance # Include the calculated distance
                    )
                )
        
        # Sort the filtered locations by distance, from closest to furthest
        nearby_drop_off_points.sort(key=lambda x: x.distance)

        if not nearby_drop_off_points:
            logger.info(f"No drop-off locations found within {search_radius_km} km for user at "
                        f"lat: {user_location.latitude}, lon: {user_location.longitude}")
            raise HTTPException(
                status_code=404,
                detail=f"No drop-off locations found in your area within {search_radius_km} km. "
                       "Please contact local waste management providers."
            )

        logger.info(f"Found {len(nearby_drop_off_points)} drop-off points within {search_radius_km} km for user: {user.email}")
        return nearby_drop_off_points

    except HTTPException as e:
        logger.warning(f"Error retrieving drop-off points: {e.detail}")
        raise
    except Exception as e:
        logger.error(f"Failed to retrieve all drop-off points for user {user.email}: {str(e)}")
        raise HTTPException(status_code=500, detail="Internal server error")


# @app.get("/drop-off-points", response_model=List[DropOffLocationWithDistance])
# async def get_all_drop_off_points(
#     user_location: UserLocation = Depends(), # Expects query parameters for latitude and longitude
#     user: User = Depends(get_current_user), # Ensures only authenticated users can access
#     db: Session = Depends(get_db)
# ):
#     """
#     Retrieves all waste drop-off locations within a 5 km radius of the user's
#     location, providing disposal instructions for each waste type.
#     Results are sorted by distance from the user (lowest to highest).
#     """
#     logger.info(f"Received request for all drop-off points from user: {user.email} at "
#                 f"lat: {user_location.latitude}, lon: {user_location.longitude}")
#     try:
#         # Fetch all available drop-off locations from the database
#         all_locations = db.query(DropOffLocation).all()

#         nearby_drop_off_points: List[DropOffLocationWithDistance] = []
        
#         # Iterate through each location to calculate distance and filter
#         for location in all_locations:
#             distance = calculate_distance(
#                 user_location.latitude, user_location.longitude,
#                 location.latitude, location.longitude
#             )

#             # Only include locations within a 5 km radius
#             if distance <= 5.0:
#                 # Get specific disposal instructions for the waste type
#                 disposal_instruction = DISPOSAL_INSTRUCTIONS.get(
#                     location.waste_type,
#                     "Follow local recycling guidelines for this waste type."
#                 )

#                 # Create an instance of the response model for this location
#                 nearby_drop_off_points.append(
#                     DropOffLocationWithDistance(
#                         waste_type=location.waste_type,
#                         disposal_instructions=disposal_instruction,
#                         pickup_schedule=location.pickup_schedule,
#                         location_name=location.location_name,
#                         address=location.address,
#                         latitude=location.latitude,
#                         longitude=location.longitude,
#                         distance=distance # Include the calculated distance
#                     )
#                 )
        
#         # Sort the filtered locations by distance, from closest to furthest
#         nearby_drop_off_points.sort(key=lambda x: x.distance)

#         if not nearby_drop_off_points:
#             logger.info(f"No drop-off locations found within 5 km for user at "
#                         f"lat: {user_location.latitude}, lon: {user_location.longitude}")
#             raise HTTPException(
#                 status_code=404,
#                 detail="No drop-off locations found in your area within 5 km. "
#                        "Please contact local waste management providers."
#             )

#         logger.info(f"Found {len(nearby_drop_off_points)} drop-off points within 5 km for user: {user.email}")
#         return nearby_drop_off_points

#     except HTTPException as e:
#         logger.warning(f"Error retrieving drop-off points: {e.detail}")
#         raise
#     except Exception as e:
#         logger.error(f"Failed to retrieve all drop-off points for user {user.email}: {str(e)}")
#         raise HTTPException(status_code=500, detail="Internal server error")
    

def map_prediction_to_label(prediction):
    labels = ["Glass","Metal","Organic","Paper","Plastic","Trash"]
    return labels[np.argmax(prediction)]