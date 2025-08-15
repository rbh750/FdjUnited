# Currency Converter API - Simple Docker Setup

A simple Dockerfile to containerize and run the Currency Converter API for easy testing.

## Prerequisites

- Docker Desktop for Windows.

## 1 Buid and Run

### 1.1 Docker Image

**Important:** run this command from the solution root directory (...\FdjUnited\), not from the Api folder:

```cmd
docker build -t currency-api -f Api/Dockerfile .
```

### 1.2 Run

```cmd
docker run -d --name currency-api -p 5000:8080 currency-api
```

### 2 Test the API

- Health Check: `http://localhost:5000/health`
- API Endpoint: `http://localhost:5000/ExchangeService`

### Example


```cmd
curl --location 'http://localhost:5000/ExchangeService' \
  --header 'accept: text/plain' \
  --header 'Content-Type: application/json' \
  --data '{
    "amount": 5,
    "inputCurrency": "AUD",
    "outputCurrency": "USD"
  }'
```