Payments API

This project is a backend application for a financial platform designed to manage payment transfers. 
It uses a Clean Architecture approach with .NET 8, SQL Server, and Kafka to handle the payment lifecycle, including risk evaluation.

Getting Started
The easiest way to run the entire application is by using Docker. 
This will spin up all the necessary services: the .NET API, a SQL Server database, and a Kafka message broker.

Prerequisites
Docker Desktop: Ensure you have Docker installed and running on your machine.

1. Build and Run with Docker Compose

First of all, update the docker-compose file with a strong password for SQL

Open your terminal or command prompt in the root directory of the project and execute the following command:

docker-compose up --build

This command will:

Build the .NET application's Docker image using the Dockerfile.

Start the sqldata service (SQL Server container).

Start the zookeeper and kafka services to enable messaging.

Run the api service, which includes the KafkaConsumer and RiskEvaluationSimulator as background services.

Wait for all services to start. You can confirm they are running by checking the Docker Desktop dashboard or the terminal output.

2. Access the API
Once the services are running, the API will be available at http://localhost:8080.

You can access the API documentation and test the endpoints using Swagger UI by navigating to:

http://localhost:8080/swagger

3. Testing the Endpoints
Create a New Payment
Endpoint: POST /api/payments

Purpose: Initiates a new payment request. This will save a record in the database with an evaluating status and send a message to Kafka for risk evaluation.

Body (JSON):

{
  "customerId": "3a1c8418-4a6c-4b6a-9b7d-6c841c3a6c9b",
  "serviceProviderId": "4a5c678a-4a6c-4b6a-9b7d-6c841c3a6c9b",
  "paymentMethodId": 1,
  "amount": 1500.00
}

Get Payment Status
Endpoint: GET /api/payments/{externalOperationId}

Purpose: Retrieves the current status of a payment. You can use the externalOperationId returned from the POST request.

Example URL: http://localhost:8080/api/payments/3a1c8418-4a6c-4b6a-9b7d-6c841c3a6c9b