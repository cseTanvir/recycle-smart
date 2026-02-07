from sqlalchemy import Column, Integer, String, Float, DateTime
from database import Base
from datetime import datetime

class User(Base):
    __tablename__ = "users"
    id = Column(Integer, primary_key=True, index=True)
    email = Column(String, unique=True, nullable=False)
    name = Column(String, nullable=False)
    hashed_password = Column(String, nullable=False)

class Classification(Base):
    __tablename__ = "classifications"
    id = Column(Integer, primary_key=True, index=True)
    user_id = Column(Integer, nullable=False)
    waste_type = Column(String, nullable=False)
    image_path = Column(String, nullable=True)
    weight = Column(Float, nullable=True)
    timestamp = Column(DateTime, default=datetime.utcnow)
    disposed_at = Column(DateTime, nullable=True)

class DropOffLocation(Base):
    __tablename__ = "drop_off_locations"
    id = Column(Integer, primary_key=True, index=True)
    waste_type = Column(String, nullable=False)
    location_name = Column(String, nullable=False)
    address = Column(String, nullable=False)
    latitude = Column(Float, nullable=False)
    longitude = Column(Float, nullable=False)
    pickup_schedule = Column(String, nullable=False)