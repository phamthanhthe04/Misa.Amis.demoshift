export class BaseModel {
  constructor(data = {}) {
    this.createdDate = data.createdDate
    this.createdBy = data.createdBy
    this.modifiedDate = data.modifiedDate
    this.modifiedBy = data.modifiedBy
  }
}

export default BaseModel
