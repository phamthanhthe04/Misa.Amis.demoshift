export class BaseRepository {
  constructor(httpClient, resourcePath) {
    this.httpClient = httpClient
    this.resourcePath = resourcePath
  }

  async getAll(params) {
    return this.httpClient.get(this.resourcePath, { params })
  }

  async getById(id) {
    return this.httpClient.get(`${this.resourcePath}/${id}`)
  }

  async create(entity) {
    return this.httpClient.post(this.resourcePath, entity)
  }

  async update(id, entity) {
    return this.httpClient.put(`${this.resourcePath}/${id}`, entity)
  }

  async delete(id) {
    return this.httpClient.delete(`${this.resourcePath}/${id}`)
  }
}

export default BaseRepository
