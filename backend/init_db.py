from database import Base, engine
from models import User, Classification, DropOffLocation
from sqlalchemy.orm import Session
from sqlalchemy import create_engine
from dotenv import load_dotenv
import os

load_dotenv()
DATABASE_URL = os.getenv("DATABASE_URL")
engine = create_engine(DATABASE_URL)

# Drop and recreate tables
Base.metadata.drop_all(bind=engine)
Base.metadata.create_all(bind=engine)

# Populate drop-off locations
locations = [
    {"waste_type": "Plastic", "location_name": "Rajshahi City Corporation", "address": "Station Road, Rajshahi", "latitude": 24.3745, "longitude": 88.6042, "pickup_schedule": "Every Wednesday, 8 AM"},
    {"waste_type": "Plastic", "location_name": "Shaheb Bazar Recycling", "address": "Shaheb Bazar, Rajshahi", "latitude": 24.3636, "longitude": 88.6247, "pickup_schedule": "Every Wednesday, 8 AM"},
    {"waste_type": "Organic", "location_name": "Talaimari Compost Facility", "address": "Talaimari, Rajshahi", "latitude": 24.3912, "longitude": 88.5813, "pickup_schedule": "Daily, 7 AM"},
    {"waste_type": "Organic", "location_name": "Padma Garden Compost", "address": "Padma Residential Area, Rajshahi", "latitude": 24.3698, "longitude": 88.5915, "pickup_schedule": "Daily, 7 AM"},
    {"waste_type": "Paper", "location_name": "Rajshahi City Corporation", "address": "Station Road, Rajshahi", "latitude": 24.3745, "longitude": 88.6042, "pickup_schedule": "Every Monday, 8 AM"},
    {"waste_type": "Paper", "location_name": "Laxmipur Recycling Point", "address": "Laxmipur, Rajshahi", "latitude": 24.3801, "longitude": 88.6178, "pickup_schedule": "Every Monday, 8 AM"},
    {"waste_type": "Glass", "location_name": "Rajshahi Recycling Center", "address": "Padma, Rajshahi", "latitude": 24.3667, "longitude": 88.5998, "pickup_schedule": "Every Friday, 8 AM"},
    {"waste_type": "Glass", "location_name": "Bhadra Recycling Hub", "address": "Bhadra, Rajshahi", "latitude": 24.3854, "longitude": 88.6102, "pickup_schedule": "Every Friday, 8 AM"},
    {"waste_type": "Metal", "location_name": "Rajshahi Recycling Center", "address": "Padma, Rajshahi", "latitude": 24.3667, "longitude": 88.5998, "pickup_schedule": "Every Tuesday, 8 AM"},
    {"waste_type": "Metal", "location_name": "Uposhohor Scrap Yard", "address": "Uposhohor, Rajshahi", "latitude": 24.4003, "longitude": 88.5924, "pickup_schedule": "Every Tuesday, 8 AM"},
    {"waste_type": "Trash", "location_name": "Nawdapara Landfill", "address": "Nawdapara, Rajshahi", "latitude": 24.4125, "longitude": 88.5756, "pickup_schedule": "Daily, 7 AM"},
    {"waste_type": "Trash", "location_name": "Boalia Waste Depot", "address": "Boalia, Rajshahi", "latitude": 24.3702, "longitude": 88.6153, "pickup_schedule": "Daily, 7 AM"}
]

def populate_locations():
    db: Session = SessionLocal()
    try:
        for loc in locations:
            existing = db.query(DropOffLocation).filter(
                DropOffLocation.waste_type == loc["waste_type"],
                DropOffLocation.location_name == loc["location_name"]
            ).first()
            if not existing:
                db_location = DropOffLocation(**loc)
                db.add(db_location)
        db.commit()
        print("Drop-off locations populated successfully")
    except Exception as e:
        print(f"Error: {str(e)}")
        db.rollback()
    finally:
        db.close()

from database import SessionLocal
populate_locations()

print("Database initialized and drop-off locations populated successfully")