import { request } from './client'

export const getProjects = (signal) => request('/projects', { signal })
export const getProject = (id, signal) => request(`/projects/${id}`, { signal })
export const createProject = (data) => request('/projects', { method: 'POST', body: data })
export const updateProject = (id, data) => request(`/projects/${id}`, { method: 'PUT', body: data })
export const deleteProject = (id) => request(`/projects/${id}`, { method: 'DELETE' })