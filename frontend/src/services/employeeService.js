import axios from 'axios'

const api = axios.create({
  baseURL: 'http://localhost:5112/api',
  headers: { 'Content-Type': 'application/json' }
})

export const employeeService = {
  getAll(search = '', department = '') {
    const params = {}
    if (search) params.search = search
    if (department) params.department = department
    return api.get('/employees', { params })
  },

  getById(id) {
    return api.get(`/employees/${id}`)
  },

  create(data) {
    return api.post('/employees', data)
  },

  update(id, data) {
    return api.put(`/employees/${id}`, data)
  },

  delete(id) {
    return api.delete(`/employees/${id}`)
  }
}
