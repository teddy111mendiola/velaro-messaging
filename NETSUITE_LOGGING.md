# NetSuite API Structured Logging

## Overview

All NetSuite API calls are now logged with structured data that can be queried in Azure App Insights. Each log entry includes:

- **ConfigId**: NetSuite configuration ID
- **IntegrationName**: Display name of the integration
- **CustomerId**: Site/Tenant ID
- **Endpoint**: Full API endpoint URL
- **Method**: HTTP method (GET, POST, PATCH, DELETE)
- **RecordType**: Type of NetSuite record (customer, salesorder, lead, etc.)
- **Timestamp**: ISO 8601 timestamp
- **Payload**: Request payload (for POST/PATCH operations)
- **Result**: Success or Error
- **Response/ErrorResponse**: API response content
- **StatusCode**: HTTP status code

## Azure App Insights Queries

### 1. Query All NetSuite API Calls by Config ID

```kusto
traces
| where message contains "NetSuite"
| extend logData = parse_json(message)
| where logData.ConfigId == 123  // Replace with your Config ID
| project
    timestamp,
    EventType = tostring(logData.EventType),
    ConfigId = toint(logData.ConfigId),
    CustomerId = toint(logData.CustomerId),
    IntegrationName = tostring(logData.IntegrationName),
    RecordType = tostring(logData.RecordType),
    Method = tostring(logData.Method),
    Endpoint = tostring(logData.Endpoint),
    Result = tostring(logData.Result),
    StatusCode = toint(logData.StatusCode)
| order by timestamp desc
```

### 2. Query NetSuite Errors by Customer ID

```kusto
traces
| where message contains "[NetSuite Error]"
| extend logData = parse_json(message)
| where logData.CustomerId == 456  // Replace with your Customer/Site ID
| project
    timestamp,
    ConfigId = toint(logData.ConfigId),
    CustomerId = toint(logData.CustomerId),
    RecordType = tostring(logData.RecordType),
    Method = tostring(logData.Method),
    Endpoint = tostring(logData.Endpoint),
    ErrorMessage = tostring(logData.ErrorMessage),
    ErrorType = tostring(logData.ErrorType),
    StatusCode = toint(logData.StatusCode),
    ErrorResponse = tostring(logData.ErrorResponse)
| order by timestamp desc
```

### 3. Query NetSuite API Calls by Integration Name

```kusto
traces
| where message contains "NetSuite"
| extend logData = parse_json(message)
| where logData.IntegrationName == "Production NetSuite"  // Replace with your integration name
| project
    timestamp,
    EventType = tostring(logData.EventType),
    RecordType = tostring(logData.RecordType),
    Method = tostring(logData.Method),
    Result = tostring(logData.Result),
    Endpoint = tostring(logData.Endpoint)
| order by timestamp desc
```

### 4. Query NetSuite API Calls by Record Type

```kusto
traces
| where message contains "NetSuite"
| extend logData = parse_json(message)
| where logData.RecordType == "customer"  // Can be: customer, lead, salesorder, supportcase, etc.
| project
    timestamp,
    EventType = tostring(logData.EventType),
    ConfigId = toint(logData.ConfigId),
    CustomerId = toint(logData.CustomerId),
    Method = tostring(logData.Method),
    Result = tostring(logData.Result),
    Payload = tostring(logData.Payload),
    Response = tostring(logData.Response)
| order by timestamp desc
```

### 5. Query Failed NetSuite API Calls with Payloads

```kusto
traces
| where message contains "[NetSuite Error]"
| extend logData = parse_json(message)
| project
    timestamp,
    ConfigId = toint(logData.ConfigId),
    CustomerId = toint(logData.CustomerId),
    RecordType = tostring(logData.RecordType),
    Method = tostring(logData.Method),
    Endpoint = tostring(logData.Endpoint),
    Payload = tostring(logData.Payload),
    ErrorMessage = tostring(logData.ErrorMessage),
    ErrorResponse = tostring(logData.ErrorResponse),
    StatusCode = toint(logData.StatusCode)
| order by timestamp desc
```

### 6. NetSuite API Success Rate by Config ID

```kusto
traces
| where message contains "NetSuite" and (message contains "Success" or message contains "Error")
| extend logData = parse_json(message)
| where logData.ConfigId == 123  // Replace with your Config ID
| summarize
    TotalCalls = count(),
    SuccessCalls = countif(logData.Result == "Success"),
    ErrorCalls = countif(logData.Result == "Error")
| extend SuccessRate = round(100.0 * SuccessCalls / TotalCalls, 2)
| project TotalCalls, SuccessCalls, ErrorCalls, SuccessRate
```

### 7. NetSuite API Performance Metrics

```kusto
traces
| where message contains "NetSuite"
| extend logData = parse_json(message)
| where logData.EventType in ("NetSuiteApiRequest", "NetSuiteApiSuccess")
| project
    timestamp,
    ConfigId = toint(logData.ConfigId),
    RecordType = tostring(logData.RecordType),
    Method = tostring(logData.Method),
    EventType = tostring(logData.EventType)
| summarize
    ApiCalls = count(),
    AvgResponseTime = avg(timestamp)
    by ConfigId, RecordType, Method
| order by ApiCalls desc
```

### 8. NetSuite Queries with Results

```kusto
traces
| where message contains "[NetSuite Query"
| extend logData = parse_json(message)
| project
    timestamp,
    ConfigId = toint(logData.ConfigId),
    CustomerId = toint(logData.CustomerId),
    Query = tostring(logData.Query),
    ResultCount = toint(logData.ResultCount),
    Result = tostring(logData.Result),
    Limit = toint(logData.Limit)
| order by timestamp desc
```

### 9. NetSuite API Errors by Type

```kusto
traces
| where message contains "[NetSuite Error]"
| extend logData = parse_json(message)
| summarize
    ErrorCount = count(),
    UniqueCustomers = dcount(logData.CustomerId)
    by ErrorType = tostring(logData.ErrorType), RecordType = tostring(logData.RecordType)
| order by ErrorCount desc
```

### 10. NetSuite API Timeline by Endpoint

```kusto
traces
| where message contains "NetSuite"
| extend logData = parse_json(message)
| where logData.Endpoint != ""
| project
    timestamp,
    Endpoint = tostring(logData.Endpoint),
    Method = tostring(logData.Method),
    Result = tostring(logData.Result),
    ConfigId = toint(logData.ConfigId)
| summarize count() by bin(timestamp, 1h), Endpoint, Result
| render timechart
```

### 11. Query Specific Config ID with Full Details

```kusto
traces
| where message contains "NetSuite"
| extend logData = parse_json(message)
| where logData.ConfigId == 123  // Replace with your Config ID
| extend
    EventType = tostring(logData.EventType),
    ConfigId = toint(logData.ConfigId),
    CustomerId = toint(logData.CustomerId),
    IntegrationName = tostring(logData.IntegrationName),
    RecordType = tostring(logData.RecordType),
    Method = tostring(logData.Method),
    Endpoint = tostring(logData.Endpoint),
    Result = tostring(logData.Result),
    StatusCode = toint(logData.StatusCode),
    Payload = tostring(logData.Payload),
    Response = tostring(logData.Response),
    ErrorMessage = tostring(logData.ErrorMessage),
    ErrorResponse = tostring(logData.ErrorResponse),
    Query = tostring(logData.Query),
    ResultCount = toint(logData.ResultCount)
| project
    timestamp,
    EventType,
    ConfigId,
    CustomerId,
    IntegrationName,
    RecordType,
    Method,
    Endpoint,
    Result,
    StatusCode,
    Payload,
    Response,
    ErrorMessage,
    ErrorResponse,
    Query,
    ResultCount
| order by timestamp desc
```

### 12. NetSuite API Errors with Stack Traces

```kusto
traces
| where message contains "[NetSuite Error]"
| extend logData = parse_json(message)
| where logData.StackTrace != ""
| project
    timestamp,
    ConfigId = toint(logData.ConfigId),
    CustomerId = toint(logData.CustomerId),
    RecordType = tostring(logData.RecordType),
    ErrorMessage = tostring(logData.ErrorMessage),
    ErrorType = tostring(logData.ErrorType),
    StackTrace = tostring(logData.StackTrace)
| order by timestamp desc
```

## Setting Up Custom Dashboard in Azure App Insights

### Step 1: Create a New Dashboard

1. Navigate to Azure Portal
2. Go to your App Insights resource
3. Click on "Dashboards" in the left menu
4. Click "New Dashboard"
5. Name it "NetSuite API Monitoring"

### Step 2: Add Tiles

Add the following tiles to your dashboard:

#### Tile 1: NetSuite API Success Rate
- Query: #6 (NetSuite API Success Rate by Config ID)
- Visualization: Scorecard

#### Tile 2: NetSuite API Errors (Last 24 Hours)
- Query: #2 (Query NetSuite Errors by Customer ID) with `| where timestamp > ago(24h)`
- Visualization: Table

#### Tile 3: NetSuite API Timeline
- Query: #10 (NetSuite API Timeline by Endpoint)
- Visualization: Time chart

#### Tile 4: NetSuite Errors by Type
- Query: #9 (NetSuite API Errors by Type)
- Visualization: Pie chart

#### Tile 5: Recent NetSuite API Calls
- Query: #1 (Query All NetSuite API Calls by Config ID) with `| take 50`
- Visualization: Table

### Step 3: Pin Queries to Dashboard

1. Run any query in App Insights
2. Click "Pin to dashboard" button
3. Select your "NetSuite API Monitoring" dashboard

## Common Troubleshooting Queries

### Find Recent Failures for a Specific Customer

```kusto
traces
| where timestamp > ago(24h)
| where message contains "[NetSuite Error]"
| extend logData = parse_json(message)
| where logData.CustomerId == YOUR_CUSTOMER_ID
| project timestamp, logData
| order by timestamp desc
```

### Identify Most Common Error Messages

```kusto
traces
| where message contains "[NetSuite Error]"
| extend logData = parse_json(message)
| summarize count() by ErrorMessage = tostring(logData.ErrorMessage)
| order by count_ desc
| take 10
```

### Track API Usage by Hour

```kusto
traces
| where message contains "NetSuite"
| where message contains "Request"
| extend logData = parse_json(message)
| summarize count() by bin(timestamp, 1h), ConfigId = toint(logData.ConfigId)
| render timechart
```

## Log Format Examples

### Success Log
```json
{
  "EventType": "NetSuiteApiSuccess",
  "ConfigId": 123,
  "IntegrationName": "Production NetSuite",
  "CustomerId": 456,
  "Endpoint": "https://company.suitetalk.api.netsuite.com/services/rest/record/v1/customer",
  "Method": "POST",
  "RecordType": "customer",
  "Result": "Success",
  "Timestamp": "2026-01-14T10:30:00Z",
  "Company": "COMPANY_ID",
  "StatusCode": 200,
  "Response": "{\"id\":\"12345\",...}"
}
```

### Error Log
```json
{
  "EventType": "NetSuiteApiError",
  "ConfigId": 123,
  "IntegrationName": "Production NetSuite",
  "CustomerId": 456,
  "Endpoint": "https://company.suitetalk.api.netsuite.com/services/rest/record/v1/customer",
  "Method": "POST",
  "RecordType": "customer",
  "Result": "Error",
  "Timestamp": "2026-01-14T10:30:00Z",
  "Company": "COMPANY_ID",
  "ErrorMessage": "Missing required field: subsidiary",
  "ErrorType": "Exception",
  "StatusCode": 400,
  "ErrorResponse": "{\"error\":\"...\"}",
  "Payload": "{\"companyname\":\"Test Company\",...}",
  "StackTrace": "..."
}
```

### Query Log
```json
{
  "EventType": "NetSuiteQuery",
  "ConfigId": 123,
  "IntegrationName": "Production NetSuite",
  "CustomerId": 456,
  "Endpoint": "query/v1/suiteql",
  "Method": "POST",
  "RecordType": "Query",
  "Query": "SELECT * FROM customer WHERE phone LIKE '%555-1234%'",
  "Timestamp": "2026-01-14T10:30:00Z",
  "Company": "COMPANY_ID",
  "Limit": 20
}
```

## Notes

- All timestamps are in ISO 8601 format (UTC)
- Payloads and responses are truncated to 5000 characters to prevent excessive log sizes
- Sensitive data (tokens, secrets) are NOT logged
- Logs are queryable immediately after being written
- Retention period follows your Azure App Insights configuration
