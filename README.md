## Overview  
This solution provides a set of projects for converting AUD to USD by calling the ExchangeRate API.

## Structure  

- API: REST endpoints for currency conversion and health check. 
- Common: shared entities and models.
- Extensions: service injection extension methods.
- Services: currency converter logic and retry policy implementation.
- Tests: **basic** unit and integration tests.

## Running the Solution  

1. API: runs in a Docker container. See `../Api/Docker-README.md` for setup instructions.
2. Tests: can be executed locally.

## Potential Improvements  

- Authentication: protect the currency converter. The ExchangeRate API is paid, so usage incurs costs.
- Throttling Policy: safeguard both APIs against excessive requests  
- Secret Management: store API keys securely (e.g., Azure Key Vault, AWS Secrets Manager)  
- Error Handling & Logging: add structured logging (e.g., Serilog, Application Insights) for proactive error tracking.
- Docker Compose: for gaining more control over the tests runtime configuration.
- CI/CD Integration: add tests to the pipeline.
