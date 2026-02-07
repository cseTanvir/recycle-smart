from pydantic import BaseModel, EmailStr, validator
from datetime import datetime
from typing import List, Optional
import re

class UserCreate(BaseModel):
    email: EmailStr
    password: str
    name: str

    @validator("password")
    def validate_password(cls, v):
        if len(v) < 8:
            raise ValueError("Password must be at least 8 characters long")
        if not re.search(r"[A-Z]", v):
            raise ValueError("Password must contain at least one uppercase letter")
        if not re.search(r"[0-9]", v):
            raise ValueError("Password must contain at least one number")
        return v

class UserResponse(BaseModel):
    name: str

    class Config:
        from_attributes = True

class ClassificationResponse(BaseModel):
    id: Optional[int] = None
    waste_type: str
    timestamp: datetime
    weight: Optional[float] = None
    disposed_at: Optional[datetime] = None

    class Config:
        from_attributes = True

class WasteSystemInfo(BaseModel):
    waste_type: str
    disposal_instructions: str
    pickup_schedule: str
    location_name: str
    address: str
    latitude: float
    longitude: float

    class Config:
        from_attributes = True

class Token(BaseModel):
    access_token: str
    token_type: str

class UserLocation(BaseModel):
    latitude: float
    longitude: float

class DropOffLocationWithDistance(BaseModel):
    waste_type: str
    disposal_instructions: str
    pickup_schedule: str
    location_name: str
    address: str
    latitude: float
    longitude: float
    distance: float # Distance from the user in kilometers

# # New schema for the overall response, containing a list of drop-off points
# class AllDropOffPointsResponse(BaseModel):
#     locations: List[DropOffLocationWithDistance]