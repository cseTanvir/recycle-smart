#!/bin/bash
#assuming your python command is py,  if you use python or python3 then change accordingly
set -e  # Exit immediately if a command exits with a non-zero status
echo "Creating and activating virtual environment..."
py -m venv venv
source ./venv/Scripts/activate

echo "Installing dependencies from requirements.txt..."
pip install -r requirements.txt

echo "Initializing the database..."
py init_db.py
