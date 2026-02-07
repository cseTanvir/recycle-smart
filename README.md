# RecycleSmart

RecycleSmart is a mobile application developed as a final year graduation project. It aims to promote recycling and environmental awareness by providing users with tools to identify recyclable materials, find nearby drop-off locations, and track their environmental impact.

## Project Description

Improper waste management is a significant global issue. Many people are unaware of what can be recycled and where to dispose of recyclable materials. RecycleSmart addresses this problem by providing a user-friendly mobile application that makes recycling easier and more accessible. The application is designed for environmentally conscious individuals who want to make a positive impact on the environment.

## System Architecture

The system consists of three main components:

*   **Frontend:** A cross-platform mobile application built with .NET MAUI.
*   **Backend:** A Python-based RESTful API built with FastAPI.
*   **Database:** A PostgreSQL database to store user data, classification history, and drop-off locations.

The mobile application communicates with the backend API to classify waste, retrieve drop-off locations, and manage user data. The backend API uses a pre-trained machine learning model (`waste_classifier.h5`) to classify waste based on images uploaded by the user.

## Features

*   **Waste Classification:** Users can take a picture of a waste item, and the application will classify it as recyclable or non-recyclable.
    *   ![Waste Classification](https://i.imgur.com/your-screenshot-1.png)
*   **Drop-off Locations:** Users can find nearby drop-off locations for recyclable materials on a map.
    *   ![Drop-off Locations](https://i.imgur.com/your-screenshot-2.png)
*   **Impact Tracking:** Users can track their recycling history and see the positive impact they have made on the environment.
    *   ![Impact Tracking](https://i.imgur.com/your-screenshot-3.png)
*   **User Authentication:** Secure user registration and login functionality.

## Technologies Used

*   **Frontend:**
    *   .NET MAUI
    *   C#
    *   XAML
*   **Backend:**
    *   Python
    *   FastAPI
    *   TensorFlow/Keras (for the waste classification model)
    *   SQLAlchemy (for database interaction)
*   **Database:**
    *   PostgreSQL
*   **Other:**
    *   Git
    *   GitHub

## Setup

### Prerequisites

*   [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
*   [Python 3.10+](https://www.python.org/downloads/)
*   [PostgreSQL](https://www.postgresql.org/download/)
*   [Git](https://git-scm.com/downloads/)

### Backend

1.  Clone the repository:

    ```bash
    git clone https://github.com/your-username/recyclesmart.git
    ```

2.  Navigate to the backend directory:

    ```bash
    cd recyclesmart/backend
    ```

3.  Create a virtual environment:

    ```bash
    python -m venv venv
    ```

4.  Activate the virtual environment:

    *   **Windows:**

        ```bash
        venv\Scripts\activate
        ```

    *   **macOS/Linux:**

        ```bash
        source venv/bin/activate
        ```

5.  Install the dependencies:

    ```bash
    pip install -r requirements.txt
    ```

6.  Create a PostgreSQL database named `recycle_db`.

7.  Create a `.env` file from the `.env.example` file and update the database credentials and other environment variables:

    ```bash
    cp .env.example .env
    ```

8.  Run the database migrations:

    ```bash
    python init_db.py
    ```

9.  Run the application:

    ```bash
    python main.py
    ```

### Frontend

1.  Open the `frontend/RecycleSmartSolution/RecycleSmartSolution.sln` file in Visual Studio.
2.  Build and run the application.

## API Endpoints

The backend API provides the following endpoints:

*   `POST /register`: Register a new user.
*   `POST /login`: Log in a user.
*   `POST /classify`: Classify a waste item from an image.
*   `GET /history`: Get the user's classification history.
*   `GET /dropoff`: Get nearby drop-off locations.

## Database Schema

![Database Schema](https://i.imgur.com/your-db-schema.png)

## Future Improvements

*   **Gamification:** Add a points and rewards system to incentivize recycling.
*   **Social Sharing:** Allow users to share their recycling achievements on social media.
*   **Barcode Scanning:** Add the ability to scan barcodes on products to get recycling information.
*   **Expanded Database:** Add more drop-off locations and information about different types of recyclable materials.

## Contributing

Pull requests are welcome. For major changes, please open an issue first to discuss what you would like to change.