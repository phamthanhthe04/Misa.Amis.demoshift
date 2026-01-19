# SHIFT API - POSTMAN COLLECTION GUIDE

## ?? COLLECTION OVERVIEW

**File**: `Shift_API_Complete_Collection_Port_7074.postman_collection.json`

B? collection Postman hoàn ch?nh cho Shift API v?i:
- ? **Port**: 7074
- ? **Auto Headers**: X-Tenant-Id, X-User-Id t? ??ng
- ? **6 nhóm APIs**: CRUD, Search/Filter, Sort, Advanced Filter, Pagination, Real-world Scenarios
- ? **35+ requests** s?n sàng s? d?ng

---

## ?? QUICK START

### 1. Import vào Postman

```bash
1. M? Postman
2. Click "Import" button (góc trên bên trái)
3. Ch?n file: Shift_API_Complete_Collection_Port_7074.postman_collection.json
4. Click "Import"
```

### 2. Environment Variables (T? ??ng)

Collection ?ã có s?n variables:

| Variable | Value | Description |
|----------|-------|-------------|
| `base_url` | `http://localhost:7074` | API base URL |
| `tenant_id` | `11111111-1111-1111-1111-111111111111` | Default Tenant ID (MISA) |
| `user_id` | `22222222-2222-2222-2222-222222222222` | Default User ID (Ph?m Th?) |
| `shift_id` | (auto set) | Saved after Create Shift |

**Auto Headers**: T?t c? requests t? ??ng có headers:
```
X-Tenant-Id: {{tenant_id}}
X-User-Id: {{user_id}}
```

### 3. Start API Server

```bash
cd MISA.AMIS.SX.Api
dotnet run --urls="http://localhost:7074"
```

### 4. Test First Request

```
GET {{base_url}}/api/shifts?pageIndex=1&pageSize=20
```

---

## ?? API GROUPS

### ?? **1. CRUD Operations (6 requests)**

| # | Name | Method | Endpoint | Description |
|---|------|--------|----------|-------------|
| 1.1 | Get All Shifts | GET | `/api/shifts` | Danh sách t?t c? ca làm vi?c |
| 1.2 | Get Shift By ID | GET | `/api/shifts/{id}` | Chi ti?t 1 ca làm vi?c |
| 1.3 | Create Shift | POST | `/api/shifts` | T?o m?i ca làm vi?c |
| 1.4 | Update Shift | PUT | `/api/shifts/{id}` | C?p nh?t ca làm vi?c |
| 1.5 | Delete Shifts | DELETE | `/api/shifts?ids=...` | Xóa nhi?u ca (bulk) |
| 1.6 | Update Status | PATCH | `/api/shifts/status` | C?p nh?t tr?ng thái (bulk) |

#### Example: Create Shift
```json
POST http://localhost:7074/api/shifts
Headers:
  X-Tenant-Id: 11111111-1111-1111-1111-111111111111
  X-User-Id: 22222222-2222-2222-2222-222222222222

Body:
{
  "shiftCode": "CA_SANG",
  "shiftName": "Ca sáng",
  "startTime": "08:00:00",
  "endTime": "12:00:00",
  "breakStartTime": "09:30:00",
  "breakEndTime": "09:45:00",
  "workingHour": 3.75,
  "breakHour": 0.25,
  "description": "Ca làm vi?c bu?i sáng",
  "status": 1
}
```

---

### ?? **2. Search & Filter (3 requests)**

| # | Name | Query Parameters | Description |
|---|------|------------------|-------------|
| 2.1 | Search by Text | `?q=sáng` | Tìm ki?m trong ShiftCode, ShiftName, Description |
| 2.2 | Filter by Status | `?status=1` | L?c theo tr?ng thái (0: Inactive, 1: Active) |
| 2.3 | Search + Filter | `?q=CA&status=1` | K?t h?p tìm ki?m và l?c |

#### Example: Search
```
GET http://localhost:7074/api/shifts?q=sáng&pageIndex=1&pageSize=20
```

---

### ?? **3. Sorting (5 requests)**

| # | Name | Sort Parameters | Description |
|---|------|-----------------|-------------|
| 3.1 | Sort by ShiftCode | `?sortBy=ShiftCode&sortDir=asc` | S?p x?p theo mã ca (A-Z) |
| 3.2 | Sort by ShiftName | `?sortBy=ShiftName&sortDir=desc` | S?p x?p theo tên (Z-A) |
| 3.3 | Sort by WorkingHour | `?sortBy=WorkingHour&sortDir=desc` | S?p x?p theo gi? làm (cao ? th?p) |
| 3.4 | Sort by CreatedAt | `?sortBy=CreatedAt&sortDir=desc` | S?p x?p m?i nh?t tr??c |
| 3.5 | Combined | `?q=CA&status=1&sortBy=WorkingHour&sortDir=desc` | Tìm + L?c + S?p x?p |

#### Sortable Columns:
- `ShiftCode`, `ShiftName`
- `StartTime`, `EndTime`
- `WorkingHour`, `BreakHour`
- `Status`
- `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`

#### Example: Sort
```
GET http://localhost:7074/api/shifts?sortBy=WorkingHour&sortDir=desc&pageIndex=1&pageSize=20
```

---

### ?? **4. Advanced Filter (8 requests)**

S? d?ng **POST /api/shifts/filter** v?i 14 operators:

| Operator | Value | SQL | Use Case |
|----------|-------|-----|----------|
| Contains | 0 | LIKE '%x%' | Mã ca ch?a "CA" |
| NotContains | 1 | NOT LIKE '%x%' | Không ch?a "TEST" |
| StartsWith | 2 | LIKE 'x%' | B?t ??u b?ng "CA_" |
| EndsWith | 3 | LIKE '%x' | K?t thúc b?ng "sáng" |
| Equals | 4 | = | Status = 1 |
| NotEquals | 5 | <> | Status <> 0 |
| GreaterThan | 6 | > | WorkingHour > 8 |
| GreaterThanOrEqual | 7 | >= | WorkingHour >= 8 |
| LessThan | 8 | < | BreakHour < 1 |
| LessThanOrEqual | 9 | <= | WorkingHour <= 12 |
| In | 10 | IN | Status IN (0,1) |
| NotIn | 11 | NOT IN | - |
| IsNull | 12 | IS NULL | - |
| IsNotNull | 13 | IS NOT NULL | - |

#### Example 1: ShiftCode Contains "CA"
```json
POST http://localhost:7074/api/shifts/filter

{
  "filters": [
    {
      "field": "ShiftCode",
      "operator": 0,
      "value": "CA"
    }
  ],
  "pageIndex": 1,
  "pageSize": 20
}
```

#### Example 2: WorkingHour >= 8 AND Status = Active
```json
{
  "filters": [
    {
      "field": "WorkingHour",
      "operator": 7,
      "value": 8.0
    },
    {
      "field": "Status",
      "operator": 4,
      "value": 1
    }
  ],
  "pageIndex": 1,
  "pageSize": 20,
  "sortBy": "WorkingHour",
  "sortDir": "desc"
}
```

#### Example 3: WorkingHour Range (7.5 to 9 hours)
```json
{
  "filters": [
    {
      "field": "WorkingHour",
      "operator": 7,
      "value": 7.5
    },
    {
      "field": "WorkingHour",
      "operator": 9,
      "value": 9.0
    }
  ],
  "pageIndex": 1,
  "pageSize": 20
}
```

---

### ?? **5. Pagination (4 requests)**

| # | Parameters | Description |
|---|------------|-------------|
| 5.1 | `pageIndex=1&pageSize=20` | Page 1, 20 items |
| 5.2 | `pageIndex=2&pageSize=20` | Page 2, 20 items |
| 5.3 | `pageIndex=1&pageSize=10` | Custom size: 10 items |
| 5.4 | `pageIndex=1&pageSize=50` | Large size: 50 items |

#### Response Structure:
```json
{
  "success": true,
  "data": {
    "items": [...],
    "totalCount": 45,
    "pageIndex": 1,
    "pageSize": 20
  },
  "message": null
}
```

**Tính toán**:
- Total pages = `Math.Ceiling(totalCount / pageSize)`
- Example: 45 records, pageSize 20 ? 3 pages

---

### ?? **6. Real-world Scenarios (5 requests)**

| # | Scenario | Description |
|---|----------|-------------|
| 6.1 | Active Morning Shifts | Tìm ca sáng ?ang ho?t ??ng, s?p x?p theo gi? b?t ??u |
| 6.2 | Long Shifts | Ca làm >= 8 gi?, active, s?p x?p theo gi? làm |
| 6.3 | Short Break Shifts | Ca có gi? ngh? <= 30 phút |
| 6.4 | Recently Created | 10 ca m?i nh?t |
| 6.5 | Standard Work Shifts | Ca t? 7-9 gi?, active |

#### Example: Active Morning Shifts
```
GET http://localhost:7074/api/shifts?q=sáng&status=1&sortBy=StartTime&sortDir=asc
```

#### Example: Long Shifts (>= 8 hours)
```json
POST http://localhost:7074/api/shifts/filter

{
  "filters": [
    {
      "field": "WorkingHour",
      "operator": 7,
      "value": 8.0
    },
    {
      "field": "Status",
      "operator": 4,
      "value": 1
    }
  ],
  "sortBy": "WorkingHour",
  "sortDir": "desc"
}
```

---

## ?? COMPLETE REQUEST EXAMPLES

### ? **1. GET All Shifts (Basic)**

```
GET http://localhost:7074/api/shifts?pageIndex=1&pageSize=20

Headers:
  X-Tenant-Id: 11111111-1111-1111-1111-111111111111
  X-User-Id: 22222222-2222-2222-2222-222222222222

Response:
{
  "success": true,
  "data": {
    "items": [
      {
        "id": "...",
        "tenantId": "11111111-1111-1111-1111-111111111111",
        "shiftCode": "CA_SANG",
        "shiftName": "Ca sáng",
        "startTime": "08:00:00",
        "endTime": "12:00:00",
        "breakStartTime": "09:30:00",
        "breakEndTime": "09:45:00",
        "workingHour": 3.75,
        "breakHour": 0.25,
        "description": "Ca làm vi?c bu?i sáng",
        "status": 1,
        "isDeleted": false,
        "createdBy": "22222222-2222-2222-2222-222222222222",
        "createdAt": "2025-01-15T10:00:00Z",
        "updatedBy": null,
        "updatedAt": null,
        "createdByName": "Ph?m Th?",
        "updatedByName": null
      }
    ],
    "totalCount": 1,
    "pageIndex": 1,
    "pageSize": 20
  }
}
```

---

### ? **2. POST Create Shift**

```
POST http://localhost:7074/api/shifts

Headers:
  X-Tenant-Id: 11111111-1111-1111-1111-111111111111
  X-User-Id: 22222222-2222-2222-2222-222222222222
  Content-Type: application/json

Body:
{
  "shiftCode": "CA_CHIEU",
  "shiftName": "Ca chi?u",
  "startTime": "13:00:00",
  "endTime": "18:00:00",
  "breakStartTime": null,
  "breakEndTime": null,
  "workingHour": 5.0,
  "breakHour": 0.0,
  "description": "Ca làm vi?c bu?i chi?u",
  "status": 1
}

Response (201 Created):
{
  "success": true,
  "data": {
    "id": "abc-123-def-456...",
    "shiftCode": "CA_CHIEU",
    "shiftName": "Ca chi?u",
    "startTime": "13:00:00",
    "endTime": "18:00:00",
    "workingHour": 5.0,
    "breakHour": 0.0,
    "status": 1,
    "createdByName": "Ph?m Th?",
    ...
  }
}
```

---

### ? **3. GET Search + Filter + Sort**

```
GET http://localhost:7074/api/shifts?q=CA&status=1&sortBy=WorkingHour&sortDir=desc&pageIndex=1&pageSize=10

Response:
{
  "success": true,
  "data": {
    "items": [
      // Shifts có mã/tên ch?a "CA", status = Active, s?p x?p theo WorkingHour gi?m d?n
    ],
    "totalCount": 5,
    "pageIndex": 1,
    "pageSize": 10
  }
}
```

---

### ? **4. POST Advanced Filter**

```
POST http://localhost:7074/api/shifts/filter

Body:
{
  "filters": [
    {
      "field": "ShiftCode",
      "operator": 0,
      "value": "CA"
    },
    {
      "field": "Status",
      "operator": 4,
      "value": 1
    },
    {
      "field": "WorkingHour",
      "operator": 7,
      "value": 4.0
    }
  ],
  "pageIndex": 1,
  "pageSize": 20,
  "sortBy": "WorkingHour",
  "sortDir": "desc"
}

Response:
{
  "success": true,
  "data": {
    "items": [
      // ShiftCode ch?a "CA" AND Status = 1 AND WorkingHour >= 4
      // Sorted by WorkingHour DESC
    ],
    "totalCount": 3,
    "pageIndex": 1,
    "pageSize": 20
  }
}
```

---

### ? **5. PATCH Update Status (Bulk)**

```
PATCH http://localhost:7074/api/shifts/status

Body:
{
  "ids": [
    "id-1",
    "id-2",
    "id-3"
  ],
  "status": 0
}

Response:
{
  "success": true,
  "data": {
    "updated": 3
  }
}
```

---

### ? **6. DELETE Shifts (Bulk)**

```
DELETE http://localhost:7074/api/shifts?ids=id-1,id-2,id-3

Response:
{
  "success": true,
  "data": {
    "deleted": 3
  }
}
```

---

## ?? CUSTOMIZATION

### Change Port
S?a `base_url` variable:
```json
{
  "key": "base_url",
  "value": "http://localhost:8080",  // Change port here
  "type": "string"
}
```

### Change Default Tenant/User
S?a `tenant_id` và `user_id` variables:
```json
{
  "key": "tenant_id",
  "value": "your-tenant-guid-here",
  "type": "string"
},
{
  "key": "user_id",
  "value": "your-user-guid-here",
  "type": "string"
}
```

### Disable Auto Headers
Xóa `Pre-request Script` trong collection settings n?u mu?n g?i headers th? công.

---

## ?? TESTING WORKFLOW

### 1. **Happy Path**
```
1. Create Shift ? Save shift_id
2. Get Shift By ID ? Verify data
3. Update Shift ? Check updated fields
4. Get All Shifts ? See in list
5. Update Status ? Change to Inactive
6. Delete Shift ? Soft delete
```

### 2. **Search & Filter**
```
1. Create 5+ shifts v?i các mã khác nhau
2. Search "CA" ? Should return shifts ch?a "CA"
3. Filter Status=1 ? Only active shifts
4. Sort by WorkingHour DESC ? Longest first
```

### 3. **Advanced Filter**
```
1. Filter WorkingHour >= 8
2. Filter WorkingHour range (7.5 to 9)
3. Filter ShiftCode StartsWith "CA_"
4. Combine multiple filters + sort
```

---

## ?? TROUBLESHOOTING

### Port ?ã ???c s? d?ng
```bash
# Ki?m tra port 7074
netstat -ano | findstr :7074

# Ho?c ??i port khác
dotnet run --urls="http://localhost:8080"
```

### Headers không ???c g?i
- Check `Pre-request Script` ?ã enable
- Ho?c thêm headers th? công cho m?i request

### Shift ID không t? ??ng save
- Check `Tests` script trong request "1.3 Create Shift"
- Script s? t? ??ng l?u `shift_id` t? response

---

## ?? REFERENCE

### Filter Operators Reference
```javascript
FilterOperator {
  Contains = 0,             // LIKE '%x%'
  NotContains = 1,          // NOT LIKE '%x%'
  StartsWith = 2,           // LIKE 'x%'
  EndsWith = 3,             // LIKE '%x'
  Equals = 4,               // =
  NotEquals = 5,            // <>
  GreaterThan = 6,          // >
  GreaterThanOrEqual = 7,   // >=
  LessThan = 8,             // <
  LessThanOrEqual = 9,      // <=
  In = 10,                  // IN
  NotIn = 11,               // NOT IN
  IsNull = 12,              // IS NULL
  IsNotNull = 13            // IS NOT NULL
}
```

### Sortable Fields
- ShiftCode, ShiftName
- StartTime, EndTime, WorkingHour, BreakHour
- Status
- CreatedAt, CreatedBy, UpdatedAt, UpdatedBy

### Searchable Fields
- ShiftCode, ShiftName, Description

---

## ?? BEST PRACTICES

1. **Pagination**: Luôn dùng pagination cho list APIs
2. **Sort**: Ch? ??nh `sortBy` và `sortDir` rõ ràng
3. **Filter**: Dùng Advanced Filter cho ?i?u ki?n ph?c t?p
4. **Headers**: Luôn g?i X-Tenant-Id và X-User-Id
5. **Error Handling**: Check response.success tr??c khi x? lý data

---

**Collection này ???c t?o cho .NET 8 API running on port 7074**  
**C?p nh?t: 2025-01-15**
