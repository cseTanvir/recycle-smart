#!/bin/bash
echo "activating virtual environment..."
source ./venv/Scripts/activate
echo "Starting the FastAPI server..."
uvicorn main:app \
  --host 0.0.0.0 --port 443 \
  --ssl-keyfile=privkey.pem \
  --ssl-certfile=certificate.pem
