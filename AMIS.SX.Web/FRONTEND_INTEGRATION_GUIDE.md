# ?? H??NG D?N TÍCH H?P FRONTEND - SHIFT API

## ?? M?C L?C
1. [C?u trúc Request/Response](#c?u-trúc-requestresponse)
2. [Danh sách Endpoint](#danh-sách-endpoint)
3. [Tích h?p cho t?ng ch?c n?ng](#tích-h?p-cho-t?ng-ch?c-n?ng)
4. [Code m?u Frontend](#code-m?u-frontend)
5. [Error Handling](#error-handling)

---

## ?? C?U TRÚC REQUEST/RESPONSE

### **Headers b?t bu?c**
```javascript
{
  "X-Tenant-Id": "fb01426a-f3a5-11f0-b3de-005056c00001",  // GUID c?a tenant
  "X-User-Id": "fb02a258-f3a5-11f0-b3de-005056c00001",   // GUID c?a user (optional)
  "Content-Type": "application/json"
}
```

### **Response Structure (Success)**
```json
{
  "success": true,
  "data": { ... },
  "message": "Success message"
}
```

### **Response Structure (Error)**
```json
{
  "success": false,
  "message": "Error message",
  "statusCode": 400
}
```

### **Pagination Response**
```json
{
  "success": true,
  "data": {
    "items": [
      {
        "id": "guid",
        "shiftCode": "CA_SANG",
        "shiftName": "Ca sáng",
        "startTime": "08:00:00",
        "endTime": "12:00:00",
        "breakStartTime": "09:00:00",
        "breakEndTime": "09:15:00",
        "workingHour": 3.75,
        "breakHour": 0.25,
        "description": "Ca làm vi?c bu?i sáng",
        "status": 1,
        "createdBy": "guid",
        "createdByName": "Ph?m Th?",
        "createdAt": "2025-01-17T08:00:00Z",
        "updatedBy": "guid",
        "updatedByName": "Nguy?n V?n A",
        "updatedAt": "2025-01-17T10:00:00Z"
      }
    ],
    "totalCount": 100,
    "pageIndex": 1,
    "pageSize": 20
  }
}
```

---

## ?? DANH SÁCH ENDPOINT

| Ch?c n?ng | Method | Endpoint | Query Params | Body |
|-----------|--------|----------|--------------|------|
| **CRUD** |
| L?y danh sách | `GET` | `/api/Shifts` | `pageIndex`, `pageSize` | - |
| L?y chi ti?t | `GET` | `/api/Shifts/{id}` | - | - |
| T?o m?i | `POST` | `/api/Shifts` | - | ShiftCreateDto |
| C?p nh?t | `PUT` | `/api/Shifts/{id}` | - | ShiftUpdateDto |
| Xóa | `DELETE` | `/api/Shifts` | `ids` (array) | - |
| **SEARCH & SORT** |
| Tìm ki?m | `GET` | `/api/Shifts` | `q`, `pageIndex`, `pageSize` | - |
| S?p x?p | `GET` | `/api/Shifts` | `sortBy`, `sortDir` | - |
| L?c tr?ng thái | `GET` | `/api/Shifts` | `status` | - |
| **ADVANCED FILTER** |
| L?c nâng cao | `POST` | `/api/Shifts/filter` | - | AdvancedFilterRequest |
| **BULK ACTIONS** |
| S?a tr?ng thái hàng lo?t | `PATCH` | `/api/Shifts/status` | - | UpdateStatusDto |
| Xóa hàng lo?t | `DELETE` | `/api/Shifts` | `ids` (array) | - |

---

## ?? TÍCH H?P CHO T?NG CH?C N?NG

### **1. CRUD Operations**

#### **1.1. L?y danh sách có phân trang**
```javascript
// Frontend Code (React/Vue/Angular)
async function getAllShifts(pageIndex = 1, pageSize = 20) {
  const response = await fetch(
    `http://localhost:7074/api/Shifts?pageIndex=${pageIndex}&pageSize=${pageSize}`,
    {
      headers: {
        'X-Tenant-Id': 'fb01426a-f3a5-11f0-b3de-005056c00001'
      }
    }
  );
  
  const result = await response.json();
  
  if (result.success) {
    return {
      shifts: result.data.items,
      totalCount: result.data.totalCount,
      currentPage: result.data.pageIndex,
      pageSize: result.data.pageSize,
      totalPages: Math.ceil(result.data.totalCount / result.data.pageSize)
    };
  }
  
  throw new Error(result.message);
}

// Usage:
const { shifts, totalCount, totalPages } = await getAllShifts(1, 20);
console.log(`Hi?n th? ${shifts.length} / ${totalCount} ca làm vi?c`);
```

#### **1.2. L?y chi ti?t m?t ca**
```javascript
async function getShiftById(shiftId) {
  const response = await fetch(
    `http://localhost:7074/api/Shifts/${shiftId}`,
    {
      headers: {
        'X-Tenant-Id': 'fb01426a-f3a5-11f0-b3de-005056c00001'
      }
    }
  );
  
  const result = await response.json();
  
  if (result.success) {
    return result.data;
  }
  
  if (response.status === 404) {
    throw new Error('Không tìm th?y ca làm vi?c');
  }
  
  throw new Error(result.message);
}

// Usage:
const shift = await getShiftById('fb05c5e9-f3a5-11f0-b3de-005056c00001');
console.log('Shift Name:', shift.shiftName);
```

#### **1.3. T?o ca m?i**
```javascript
async function createShift(shiftData) {
  const response = await fetch(
    'http://localhost:7074/api/Shifts',
    {
      method: 'POST',
      headers: {
        'X-Tenant-Id': 'fb01426a-f3a5-11f0-b3de-005056c00001',
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({
        shiftCode: shiftData.shiftCode,
        shiftName: shiftData.shiftName,
        startTime: shiftData.startTime,      // "08:00:00"
        endTime: shiftData.endTime,          // "12:00:00"
        breakStartTime: shiftData.breakStartTime,  // "09:00:00" (optional)
        breakEndTime: shiftData.breakEndTime,      // "09:15:00" (optional)
        workingHour: 0,  // Backend s? t? ??ng tính
        breakHour: 0,    // Backend s? t? ??ng tính
        description: shiftData.description,
        status: 1
      })
    }
  );
  
  const result = await response.json();
  
  if (result.success) {
    return result.data;
  }
  
  throw new Error(result.message);
}

// Usage:
const newShift = await createShift({
  shiftCode: 'CA_SANG_NEW',
  shiftName: 'Ca sáng m?i',
  startTime: '08:00:00',
  endTime: '12:00:00',
  breakStartTime: '09:00:00',
  breakEndTime: '09:15:00',
  description: 'Ca làm vi?c bu?i sáng'
});
```

#### **1.4. C?p nh?t ca**
```javascript
async function updateShift(shiftId, shiftData) {
  const response = await fetch(
    `http://localhost:7074/api/Shifts/${shiftId}`,
    {
      method: 'PUT',
      headers: {
        'X-Tenant-Id': 'fb01426a-f3a5-11f0-b3de-005056c00001',
        'Content-Type': 'application/json'
      },
      body: JSON.stringify(shiftData)
    }
  );
  
  const result = await response.json();
  
  if (result.success) {
    return result.data;
  }
  
  throw new Error(result.message);
}
```

#### **1.5. Xóa ca (??n ho?c nhi?u)**
```javascript
async function deleteShifts(shiftIds) {
  // shiftIds có th? là string (1 ID) ho?c array (nhi?u IDs)
  const ids = Array.isArray(shiftIds) ? shiftIds : [shiftIds];
  
  const queryString = ids.map(id => `ids=${id}`).join('&');
  
  const response = await fetch(
    `http://localhost:7074/api/Shifts?${queryString}`,
    {
      method: 'DELETE',
      headers: {
        'X-Tenant-Id': 'fb01426a-f3a5-11f0-b3de-005056c00001'
      }
    }
  );
  
  const result = await response.json();
  
  if (result.success) {
    return result.data.deleted;  // S? l??ng ?ã xóa
  }
  
  throw new Error(result.message);
}

// Usage:
await deleteShifts('single-guid');  // Xóa 1
await deleteShifts(['guid1', 'guid2', 'guid3']);  // Xóa nhi?u
```

---

### **2. Tìm ki?m & S?p x?p**

#### **2.1. Tìm ki?m theo t? khóa**
```javascript
async function searchShifts(keyword, pageIndex = 1, pageSize = 20) {
  const response = await fetch(
    `http://localhost:7074/api/Shifts?q=${encodeURIComponent(keyword)}&pageIndex=${pageIndex}&pageSize=${pageSize}`,
    {
      headers: {
        'X-Tenant-Id': 'fb01426a-f3a5-11f0-b3de-005056c00001'
      }
    }
  );
  
  const result = await response.json();
  return result.success ? result.data : null;
}

// Usage:
const results = await searchShifts('ca sang');
```

#### **2.2. S?p x?p**
```javascript
async function getShiftsSorted(sortColumn, sortDirection, pageIndex = 1, pageSize = 20) {
  // sortColumn: 'ShiftCode', 'ShiftName', 'StartTime', 'WorkingHour', 'Status', 'CreatedAt', etc.
  // sortDirection: 'asc' ho?c 'desc'
  
  const response = await fetch(
    `http://localhost:7074/api/Shifts?sortBy=${sortColumn}&sortDir=${sortDirection}&pageIndex=${pageIndex}&pageSize=${pageSize}`,
    {
      headers: {
        'X-Tenant-Id': 'fb01426a-f3a5-11f0-b3de-005056c00001'
      }
    }
  );
  
  const result = await response.json();
  return result.success ? result.data : null;
}

// Usage - Frontend Table Component:
const onColumnClick = async (column) => {
  const newDirection = sortState.column === column && sortState.direction === 'asc' ? 'desc' : 'asc';
  const data = await getShiftsSorted(column, newDirection);
  setSortState({ column, direction: newDirection });
  setShifts(data.items);
};
```

#### **2.3. L?c theo tr?ng thái**
```javascript
async function filterByStatus(status, pageIndex = 1, pageSize = 20) {
  // status: 1 = ?ang ho?t ??ng, 0 = Ng?ng ho?t ??ng, null = T?t c?
  
  const url = status !== null
    ? `http://localhost:7074/api/Shifts?status=${status}&pageIndex=${pageIndex}&pageSize=${pageSize}`
    : `http://localhost:7074/api/Shifts?pageIndex=${pageIndex}&pageSize=${pageSize}`;
  
  const response = await fetch(url, {
    headers: {
      'X-Tenant-Id': 'fb01426a-f3a5-11f0-b3de-005056c00001'
    }
  });
  
  const result = await response.json();
  return result.success ? result.data : null;
}

// Usage - Dropdown Status:
<select onChange={(e) => filterByStatus(e.target.value === '' ? null : parseInt(e.target.value))}>
  <option value="">T?t c?</option>
  <option value="1">?ang ho?t ??ng</option>
  <option value="0">Ng?ng ho?t ??ng</option>
</select>
```

#### **2.4. K?t h?p Search + Sort + Filter**
```javascript
async function getShiftsAdvanced({
  keyword = null,
  status = null,
  sortBy = 'ShiftCode',
  sortDir = 'asc',
  pageIndex = 1,
  pageSize = 20
}) {
  const params = new URLSearchParams({
    pageIndex: pageIndex.toString(),
    pageSize: pageSize.toString()
  });
  
  if (keyword) params.append('q', keyword);
  if (status !== null) params.append('status', status.toString());
  if (sortBy) {
    params.append('sortBy', sortBy);
    params.append('sortDir', sortDir);
  }
  
  const response = await fetch(
    `http://localhost:7074/api/Shifts?${params.toString()}`,
    {
      headers: {
        'X-Tenant-Id': 'fb01426a-f3a5-11f0-b3de-005056c00001'
      }
    }
  );
  
  const result = await response.json();
  return result.success ? result.data : null;
}

// Usage:
const data = await getShiftsAdvanced({
  keyword: 'ca',
  status: 1,
  sortBy: 'WorkingHour',
  sortDir: 'desc',
  pageIndex: 1,
  pageSize: 20
});
```

---

### **3. L?c Nâng Cao (Advanced Filter)**

#### **3.1. C?u trúc Request**
```javascript
{
  "pageIndex": 1,
  "pageSize": 20,
  "filters": [
    {
      "field": "ShiftCode",           // Tên tr??ng
      "operator": "Contains",         // Toán t? l?c
      "value": "SANG"                 // Giá tr? l?c
    }
  ],
  "sortBy": "ShiftCode",              // Optional
  "sortDir": "asc"                    // Optional
}
```

#### **3.2. Danh sách FilterOperator**

| Toán t? | Enum Value | Áp d?ng cho | Mô t? | UI Display |
|---------|------------|-------------|-------|------------|
| `Contains` | 0 | TEXT | Ch?a | "Ch?a" |
| `NotContains` | 1 | TEXT | Không ch?a | "Không ch?a" |
| `StartsWith` | 2 | TEXT | B?t ??u v?i | "B?t ??u v?i" |
| `EndsWith` | 3 | TEXT | K?t thúc v?i | "K?t thúc v?i" |
| `Equals` | 4 | TEXT, NUMBER, STATUS | B?ng | "B?ng" |
| `NotEquals` | 5 | TEXT, NUMBER | Khác | "Khác" |
| `GreaterThan` | 6 | NUMBER | L?n h?n | ">" |
| `GreaterThanOrEqual` | 7 | NUMBER | L?n h?n ho?c b?ng | ">=" |
| `LessThan` | 8 | NUMBER | Nh? h?n | "<" |
| `LessThanOrEqual` | 9 | NUMBER | Nh? h?n ho?c b?ng | "<=" |
| `In` | 10 | TEXT, NUMBER | Trong danh sách | "Trong" |
| `NotIn` | 11 | TEXT, NUMBER | Không trong danh sách | "Không trong" |
| `IsNull` | 12 | ALL | Là null | "R?ng" |
| `IsNotNull` | 13 | ALL | Không null | "Không r?ng" |

#### **3.3. Các tr??ng có th? l?c nâng cao**

| Tr??ng | Field Name | Lo?i | Operators h? tr? |
|--------|------------|------|------------------|
| Mã ca | `ShiftCode` | TEXT | Contains, NotContains, StartsWith, EndsWith, Equals, NotEquals |
| Tên ca | `ShiftName` | TEXT | Contains, NotContains, StartsWith, EndsWith, Equals, NotEquals |
| T?ng gi? làm | `WorkingHour` | NUMBER | Equals, NotEquals, >, >=, <, <= |
| T?ng gi? ngh? | `BreakHour` | NUMBER | Equals, NotEquals, >, >=, <, <= |
| Tr?ng thái | `Status` | NUMBER | Equals (dropdown: 0 ho?c 1) |

**?? KHÔNG l?c nâng cao:** `StartTime`, `EndTime`, `BreakStartTime`, `BreakEndTime`

#### **3.4. Code m?u cho UI L?c nâng cao**

```javascript
// React Component Example
function AdvancedFilterDialog() {
  const [filters, setFilters] = useState([]);
  
  const addFilter = () => {
    setFilters([...filters, {
      field: 'ShiftCode',
      operator: 'Contains',
      value: ''
    }]);
  };
  
  const removeFilter = (index) => {
    setFilters(filters.filter((_, i) => i !== index));
  };
  
  const updateFilter = (index, key, value) => {
    const newFilters = [...filters];
    newFilters[index][key] = value;
    setFilters(newFilters);
  };
  
  const applyFilters = async () => {
    const response = await fetch(
      'http://localhost:7074/api/Shifts/filter',
      {
        method: 'POST',
        headers: {
          'X-Tenant-Id': 'fb01426a-f3a5-11f0-b3de-005056c00001',
          'Content-Type': 'application/json'
        },
        body: JSON.stringify({
          pageIndex: 1,
          pageSize: 20,
          filters: filters,
          sortBy: 'ShiftCode',
          sortDir: 'asc'
        })
      }
    );
    
    const result = await response.json();
    
    if (result.success) {
      return result.data;
    }
    
    throw new Error(result.message);
  };
  
  return (
    <div>
      {filters.map((filter, index) => (
        <div key={index}>
          {/* Dropdown ch?n Field */}
          <select 
            value={filter.field} 
            onChange={(e) => updateFilter(index, 'field', e.target.value)}
          >
            <option value="ShiftCode">Mã ca</option>
            <option value="ShiftName">Tên ca</option>
            <option value="WorkingHour">T?ng gi? làm</option>
            <option value="BreakHour">T?ng gi? ngh?</option>
            <option value="Status">Tr?ng thái</option>
          </select>
          
          {/* Dropdown ch?n Operator (d?a vào field type) */}
          <select 
            value={filter.operator} 
            onChange={(e) => updateFilter(index, 'operator', e.target.value)}
          >
            {filter.field === 'Status' ? (
              <option value="Equals">B?ng</option>
            ) : filter.field === 'WorkingHour' || filter.field === 'BreakHour' ? (
              <>
                <option value="Equals">B?ng</option>
                <option value="NotEquals">Khác</option>
                <option value="GreaterThan">{">"}</option>
                <option value="GreaterThanOrEqual">{">="}</option>
                <option value="LessThan">{"<"}</option>
                <option value="LessThanOrEqual">{"<="}</option>
              </>
            ) : (
              <>
                <option value="Contains">Ch?a</option>
                <option value="NotContains">Không ch?a</option>
                <option value="StartsWith">B?t ??u v?i</option>
                <option value="EndsWith">K?t thúc v?i</option>
                <option value="Equals">B?ng</option>
                <option value="NotEquals">Khác</option>
              </>
            )}
          </select>
          
          {/* Input ho?c Dropdown cho Value */}
          {filter.field === 'Status' ? (
            <select 
              value={filter.value} 
              onChange={(e) => updateFilter(index, 'value', parseInt(e.target.value))}
            >
              <option value="1">?ang ho?t ??ng</option>
              <option value="0">Ng?ng ho?t ??ng</option>
            </select>
          ) : (
            <input 
              type={filter.field === 'WorkingHour' || filter.field === 'BreakHour' ? 'number' : 'text'}
              value={filter.value} 
              onChange={(e) => updateFilter(index, 'value', e.target.value)}
              placeholder="Nh?p giá tr?..."
            />
          )}
          
          <button onClick={() => removeFilter(index)}>Xóa</button>
        </div>
      ))}
      
      <button onClick={addFilter}>+ Thêm ?i?u ki?n</button>
      <button onClick={applyFilters}>Áp d?ng</button>
    </div>
  );
}
```

#### **3.5. Ví d? Request/Response**

**Example 1: L?c TEXT v?i Contains**
```javascript
// Request
{
  "pageIndex": 1,
  "pageSize": 20,
  "filters": [
    {
      "field": "ShiftCode",
      "operator": "Contains",
      "value": "SANG"
    }
  ]
}

// Response
{
  "success": true,
  "data": {
    "items": [
      { "shiftCode": "CA_SANG", ... },
      { "shiftCode": "CA_SANG_2", ... }
    ],
    "totalCount": 2,
    "pageIndex": 1,
    "pageSize": 20
  }
}
```

**Example 2: L?c NUMBER v?i GreaterThanOrEqual**
```javascript
// Request
{
  "pageIndex": 1,
  "pageSize": 20,
  "filters": [
    {
      "field": "WorkingHour",
      "operator": "GreaterThanOrEqual",
      "value": 8
    }
  ]
}
```

**Example 3: Multiple Filters (AND logic)**
```javascript
// Request
{
  "pageIndex": 1,
  "pageSize": 20,
  "filters": [
    {
      "field": "ShiftCode",
      "operator": "Contains",
      "value": "CA"
    },
    {
      "field": "Status",
      "operator": "Equals",
      "value": 1
    },
    {
      "field": "WorkingHour",
      "operator": "GreaterThanOrEqual",
      "value": 8
    }
  ],
  "sortBy": "WorkingHour",
  "sortDir": "desc"
}

// Gi?i thích: 
// L?c các shift th?a mãn T?T C? ?i?u ki?n:
// - Mã ca CH?A "CA" AND
// - Tr?ng thái = 1 (Ho?t ??ng) AND
// - T?ng gi? làm >= 8
// Sau ?ó s?p x?p theo WorkingHour gi?m d?n
```

---

### **4. Bulk Actions**

#### **4.1. C?p nh?t tr?ng thái hàng lo?t**
```javascript
async function bulkUpdateStatus(shiftIds, newStatus) {
  // shiftIds: array of GUIDs
  // newStatus: 1 (Ho?t ??ng) ho?c 0 (Ng?ng)
  
  const response = await fetch(
    'http://localhost:7074/api/Shifts/status',
    {
      method: 'PATCH',
      headers: {
        'X-Tenant-Id': 'fb01426a-f3a5-11f0-b3de-005056c00001',
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({
        ids: shiftIds,
        status: newStatus
      })
    }
  );
  
  const result = await response.json();
  
  if (result.success) {
    return result.data.updated;  // S? l??ng ?ã c?p nh?t
  }
  
  throw new Error(result.message);
}

// Usage - Frontend Table v?i checkbox:
const selectedShifts = ['guid1', 'guid2', 'guid3'];

// Kích ho?t các shift ?ã ch?n:
await bulkUpdateStatus(selectedShifts, 1);

// Ng?ng ho?t ??ng các shift ?ã ch?n:
await bulkUpdateStatus(selectedShifts, 0);
```

#### **4.2. UI Component cho Bulk Actions**
```javascript
// React Component Example
function ShiftTable() {
  const [shifts, setShifts] = useState([]);
  const [selectedIds, setSelectedIds] = useState([]);
  
  const handleSelectAll = (checked) => {
    if (checked) {
      setSelectedIds(shifts.map(s => s.id));
    } else {
      setSelectedIds([]);
    }
  };
  
  const handleSelectOne = (id, checked) => {
    if (checked) {
      setSelectedIds([...selectedIds, id]);
    } else {
      setSelectedIds(selectedIds.filter(x => x !== id));
    }
  };
  
  const handleBulkActivate = async () => {
    if (selectedIds.length === 0) {
      alert('Ch?a ch?n ca làm vi?c nào');
      return;
    }
    
    const count = await bulkUpdateStatus(selectedIds, 1);
    alert(`?ã kích ho?t ${count} ca làm vi?c`);
    
    // Reload data
    await loadShifts();
    setSelectedIds([]);
  };
  
  const handleBulkDeactivate = async () => {
    if (selectedIds.length === 0) {
      alert('Ch?a ch?n ca làm vi?c nào');
      return;
    }
    
    const count = await bulkUpdateStatus(selectedIds, 0);
    alert(`?ã ng?ng ${count} ca làm vi?c`);
    
    await loadShifts();
    setSelectedIds([]);
  };
  
  const handleBulkDelete = async () => {
    if (selectedIds.length === 0) {
      alert('Ch?a ch?n ca làm vi?c nào');
      return;
    }
    
    if (!confirm(`Xóa ${selectedIds.length} ca làm vi?c?`)) {
      return;
    }
    
    const count = await deleteShifts(selectedIds);
    alert(`?ã xóa ${count} ca làm vi?c`);
    
    await loadShifts();
    setSelectedIds([]);
  };
  
  return (
    <div>
      {/* Bulk Action Toolbar */}
      <div className="bulk-actions">
        <button 
          onClick={handleBulkActivate} 
          disabled={selectedIds.length === 0}
        >
          ? Kích ho?t ({selectedIds.length})
        </button>
        
        <button 
          onClick={handleBulkDeactivate} 
          disabled={selectedIds.length === 0}
        >
          ? Ng?ng ho?t ??ng ({selectedIds.length})
        </button>
        
        <button 
          onClick={handleBulkDelete} 
          disabled={selectedIds.length === 0}
          className="danger"
        >
          ?? Xóa ({selectedIds.length})
        </button>
      </div>
      
      {/* Table */}
      <table>
        <thead>
          <tr>
            <th>
              <input 
                type="checkbox" 
                checked={selectedIds.length === shifts.length && shifts.length > 0}
                onChange={(e) => handleSelectAll(e.target.checked)}
              />
            </th>
            <th>Mã ca</th>
            <th>Tên ca</th>
            <th>Tr?ng thái</th>
            {/* ... */}
          </tr>
        </thead>
        <tbody>
          {shifts.map(shift => (
            <tr key={shift.id}>
              <td>
                <input 
                  type="checkbox" 
                  checked={selectedIds.includes(shift.id)}
                  onChange={(e) => handleSelectOne(shift.id, e.target.checked)}
                />
              </td>
              <td>{shift.shiftCode}</td>
              <td>{shift.shiftName}</td>
              <td>{shift.status === 1 ? 'Ho?t ??ng' : 'Ng?ng'}</td>
              {/* ... */}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
```

---

## ?? ERROR HANDLING

### **Các lo?i l?i th??ng g?p**

| Status Code | Error | Nguyên nhân | X? lý |
|-------------|-------|-------------|-------|
| `400` | Bad Request | Thi?u header, d? li?u không h?p l? | Ki?m tra request format |
| `404` | Not Found | Không tìm th?y shift | Hi?n th? thông báo "Không tìm th?y" |
| `409` | Conflict | Mã ca ?ã t?n t?i | Yêu c?u nh?p mã khác |
| `500` | Internal Server Error | L?i server | Th? l?i ho?c liên h? admin |

### **Error Handling Code**
```javascript
async function apiCall(url, options) {
  try {
    const response = await fetch(url, options);
    const result = await response.json();
    
    if (result.success) {
      return result.data;
    }
    
    // Handle specific errors
    switch (response.status) {
      case 400:
        throw new Error(`D? li?u không h?p l?: ${result.message}`);
      
      case 404:
        throw new Error('Không tìm th?y d? li?u');
      
      case 409:
        throw new Error(`Trùng l?p: ${result.message}`);
      
      default:
        throw new Error(result.message || 'Có l?i x?y ra');
    }
    
  } catch (error) {
    console.error('API Error:', error);
    throw error;
  }
}

// Usage with error handling:
try {
  const shift = await getShiftById(shiftId);
  console.log('Success:', shift);
} catch (error) {
  if (error.message.includes('Không tìm th?y')) {
    showNotFoundMessage();
  } else {
    showErrorMessage(error.message);
  }
}
```

---

## ?? UI PATTERNS KHUY?N NGH?

### **1. Table Header v?i Sort**
```html
<th onClick={() => handleSort('ShiftCode')}>
  Mã ca
  {sortColumn === 'ShiftCode' && (
    sortDirection === 'asc' ? '?' : '?'
  )}
</th>
```

### **2. Dropdown L?c Tr?ng Thái**
```html
<select onChange={(e) => handleStatusFilter(e.target.value)}>
  <option value="">T?t c? tr?ng thái</option>
  <option value="1">? ?ang ho?t ??ng</option>
  <option value="0">? Ng?ng ho?t ??ng</option>
</select>
```

### **3. Search Box**
```html
<input 
  type="text" 
  placeholder="Tìm ki?m mã ca, tên ca..." 
  value={searchKeyword}
  onChange={(e) => setSearchKeyword(e.target.value)}
  onKeyPress={(e) => e.key === 'Enter' && handleSearch()}
/>
<button onClick={handleSearch}>?? Tìm</button>
```

### **4. Pagination**
```html
<div className="pagination">
  <button onClick={() => goToPage(1)} disabled={currentPage === 1}>
    «« ??u
  </button>
  
  <button onClick={() => goToPage(currentPage - 1)} disabled={currentPage === 1}>
    ‹ Tr??c
  </button>
  
  <span>Trang {currentPage} / {totalPages}</span>
  
  <button onClick={() => goToPage(currentPage + 1)} disabled={currentPage === totalPages}>
    Sau ›
  </button>
  
  <button onClick={() => goToPage(totalPages)} disabled={currentPage === totalPages}>
    Cu?i »»
  </button>
</div>
```

---

## ?? COMPLETE API CLIENT

?ây là m?t API client hoàn ch?nh b?n có th? dùng trong d? án:

```javascript
// shiftApi.js

const BASE_URL = 'http://localhost:7074/api/Shifts';
const DEFAULT_TENANT_ID = 'fb01426a-f3a5-11f0-b3de-005056c00001';

class ShiftApiClient {
  constructor(tenantId = DEFAULT_TENANT_ID) {
    this.tenantId = tenantId;
  }
  
  async request(endpoint, options = {}) {
    const url = endpoint.startsWith('http') ? endpoint : `${BASE_URL}${endpoint}`;
    
    const headers = {
      'X-Tenant-Id': this.tenantId,
      ...options.headers
    };
    
    if (options.body && typeof options.body === 'object') {
      headers['Content-Type'] = 'application/json';
      options.body = JSON.stringify(options.body);
    }
    
    try {
      const response = await fetch(url, { ...options, headers });
      const result = await response.json();
      
      if (result.success) {
        return result.data;
      }
      
      throw new Error(result.message);
    } catch (error) {
      console.error('API Error:', error);
      throw error;
    }
  }
  
  // CRUD
  async getAll(params = {}) {
    const queryString = new URLSearchParams({
      pageIndex: params.pageIndex || 1,
      pageSize: params.pageSize || 20,
      ...(params.q && { q: params.q }),
      ...(params.status !== undefined && { status: params.status }),
      ...(params.sortBy && { sortBy: params.sortBy }),
      ...(params.sortDir && { sortDir: params.sortDir })
    }).toString();
    
    return this.request(`?${queryString}`);
  }
  
  async getById(id) {
    return this.request(`/${id}`);
  }
  
  async create(data) {
    return this.request('', {
      method: 'POST',
      body: data
    });
  }
  
  async update(id, data) {
    return this.request(`/${id}`, {
      method: 'PUT',
      body: data
    });
  }
  
  async delete(ids) {
    const idsArray = Array.isArray(ids) ? ids : [ids];
    const queryString = idsArray.map(id => `ids=${id}`).join('&');
    return this.request(`?${queryString}`, {
      method: 'DELETE'
    });
  }
  
  // Advanced Filter
  async filter(filterRequest) {
    return this.request('/filter', {
      method: 'POST',
      body: filterRequest
    });
  }
  
  // Bulk Actions
  async bulkUpdateStatus(ids, status) {
    return this.request('/status', {
      method: 'PATCH',
      body: { ids, status }
    });
  }
}

// Export singleton
export const shiftApi = new ShiftApiClient();

// Usage:
// import { shiftApi } from './shiftApi';
// const shifts = await shiftApi.getAll({ pageIndex: 1, pageSize: 20 });
```

---

## ? CHECKLIST TÍCH H?P

- [ ] Setup base URL và headers
- [ ] Implement CRUD operations
- [ ] Implement search v?i keyword
- [ ] Implement sort cho t?t c? c?t hi?n th?
- [ ] Implement filter theo status
- [ ] Implement advanced filter v?i multiple conditions
- [ ] Implement pagination
- [ ] Implement bulk update status
- [ ] Implement bulk delete
- [ ] Error handling cho t?t c? API calls
- [ ] Loading states cho async operations
- [ ] Success/Error notifications
- [ ] Confirm dialog tr??c khi delete
- [ ] Validate input tr??c khi g?i API

---

## ?? NEXT STEPS

1. **Import Postman Collection** ?? test t?t c? endpoints
2. **Review c?u trúc response** ?? map vào frontend models
3. **Implement API client** (nh? ví d? trên)
4. **Build UI components** theo patterns khuy?n ngh?
5. **Test error cases** ?? handle ??y ??
6. **Optimize performance** v?i caching n?u c?n

---

**Good luck v?i tích h?p! ??**
