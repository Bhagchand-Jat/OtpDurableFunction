📘 OTP Report Processing – Azure Durable Functions (Clean Architecture, .NET 8)
📝 Overview

OTP Durable Function is an Azure Functions App (Isolated Worker model) designed to process OTP (On-Time Performance) flight records.
It supports XML or JSON inputs, performs lookup resolution, validates data, and creates OTP report records in Dataverse.

Core features:

Accepts XML or JSON with automatic conversion

Streaming JSON parsing (memory-efficient)

Validation of OTP fields

Durable orchestration pipeline

Parallel record processing

Automatic lookup resolution/creation

Business-unit–scoped lookups (SFOTEC only)

Dataverse retry logic + caching

Fully DI-driven architecture

🏗️ Architecture
Http Trigger -> Input Processing -> Durable Orchestrator
                 |                       |
                 v                       v
        Normalize XML/JSON      Load Alternate Key Metadata
                 |                       |
                 v                       v
            Parse Records -> Resolve Lookups (per entity)
                                   |
                                   v
                         DataverseRepository
                 ℹ Business Unit Filter (SFOTEC)
                 ℹ Create Missing Lookup Values
                                   |
                                   v
                     Parallel OTP Record Creation
                                   |
                                   v
                          Orchestrator Aggregation
                                   |
                                   v
                               HTTP Response

🔧 Components Breakdown
1. Http Trigger

File: OtpHttpTrigger.cs

Responsibilities:

Accept POST request (/otp/process)

Read raw body

Detect XML or JSON (XmlJsonConverter.IsXmlRequest)

Convert XML → JSON (if needed)

Streaming parse records

Validate every record (ValidationUtil)

Start durable orchestrator

Wait for orchestrator completion

Return OtpDataResponse

2. XmlJsonConverter

Features:

Detect XML content type

Stream parse XML <Item> objects

Convert to JSON array for downstream processing

Streaming JSON parser using Utf8JsonReader

Advantages:

Handles 10,000+ records cheaply

Low memory footprint

Handles mixed types

3. ValidationUtil

Enforces field integrity:

Required vs optional string

Optional dates

Ensures correct format

Returns meaningful error messages

4. Durable Orchestrator

File: OtpOrchestrator.cs

Flow:

Load records from trigger input

Retrieve alternate key metadata for all lookup entities

For each lookup entity → call LookupMapperActivity

Build global LookupMappings (keys + ID maps)

For every OTP record → call ProcessOtpRecordActivity in parallel

Aggregate success/failure

Return OtpDataResponse

5. AlternateKeyMetadataActivity

Uses:

ILookupService.GetAlternateKeysMetadataAsync()


Returns dictionary:

{
  "arp_flight": "arp_flightnumber",
  "arp_parkingstand": "arp_standcode",
  ...
}

6. LookupMapperActivity

Resolves or creates lookup references:

Two-step process:

Extract all values for lookup fields

ResolveOrCreate Lookups via IDataverseRepository

Returns map like:

{
  "arp_flight": {
      "AA123": "guid",
      "SQ31": "guid"
  }
}

7. ProcessingService

(Not modified per requirement)

Maps record fields to arp_OTPReport entity

Uses lookup maps to convert string → EntityReference

Creates OTP record in Dataverse

Returns success/failure

8. DataverseRepository (updated)

🔥 Business Unit Scoped Lookups
All lookup resolution is filtered by:

owningbusinessunit = SFOTEC


All created lookup records are stored under SFOTEC.

Features:

Alternate key metadata retrieval

Streaming lookup resolution with:

Business-unit scoping

Automatic creation of missing values

BU lookup caching

Retry logic for transient Dataverse errors

Uses IMemoryCache

Uses ServiceClient from Microsoft.PowerPlatform.Dataverse.Client

⚙️ Configuration

Environment variables required:

Variable	Description
TENANT_ID	Azure AD Tenant
CLIENT_ID	App Registration Client ID
CLIENT_SECRET	Client secret for Dataverse access
DATAVERSE_URL	Dataverse instance URL

Your startup performs strict validation:

Missing environment variables: CLIENT_SECRET, DATAVERSE_URL

🧩 Dependency Injection

All services are registered via:

ServiceRegistration.AddOtpServices()

Includes:

EnvironmentValidator

DataverseRepository

LookupService

ProcessingService

InputProcessingService

IMemoryCache

DataverseOptions

🔐 Dataverse Lookups Restricted to SFOTEC Only

Implemented inside ResolveOrCreateEntitiesAsync:

rootFilter.AddCondition("owningbusinessunit", ConditionOperator.Equal, businessUnitId);


Creation:

["owningbusinessunit"] = new EntityReference("businessunit", businessUnitId)


This ensures:

No cross-BU pollution

Repeat runs do NOT recreate lookup records

Lookup values are strictly scoped

☁️ Azure Durable Function Execution Flow
1. HTTP Trigger

User submits XML or JSON

2. InputProcessingService

Normalize XML/JSON

Stream parse

Validate records

3. Durable Orchestrator

Load alternate keys

Resolve lookups

Process OTP entities in parallel

4. Activity Functions

LookupMapperActivity

AlternateKeyMetadataActivity

ProcessOtpRecordActivity

5. Return aggregated result
📘 Folder Structure
/OtpDurableFunction
│── Application
│   ├── Interfaces
│   ├── Services
│
│── Domain
│   ├── Models
│
│── Functions
│   ├── Triggers
│   ├── Orchestrators
│   ├── Activities
│
│── Infrastructure
│   ├── Dataverse
│   ├── ServiceRegistration.cs
│
│── Utilities

🧪 Testing Recommendations
Unit Test Layers:
Layer	Test Type
InputProcessingService	XML→JSON→Validation
DataverseRepository	Mock ServiceClient (FakeXrmEasy recommended)
LookupService	Field/entity mapping correctness
Orchestrator	DurableTask TestHost
ValidationUtil	Date/string rules
🚨 Error Handling & Retry Strategy

All Dataverse calls go through:

ExecuteWithRetryAsync()


Handles:

429 (rate limits)

500/502/503

Timeouts

Force exponential backoff delay

🚀 Performance Optimizations

Streaming parsing (no JToken or DOM)

IMemoryCache for:

Business unit ID

Alternate key metadata

Lookup list de-duplication

Parallel activities inside orchestration

Lightweight OData payload (ColumnSet minimized)

❤️ Support for Large Payloads

Tested for:

4000+ OTP records

XML payload > 5MB

JSON arrays with 10K objects

Orchestration fan-out/fan-in pattern

📦 Final Notes

This implementation ensures:

Correct Dataverse BU isolation

Durable + scalable orchestration

Clean separation of concerns

High performance lookup caching

Safe parallel record creation

Flexible XML/JSON ingestion