import { request } from './client'

export const getBlogposts = (signal) => request('/blogposts', { signal })
export const getBlogpost = (id, signal) => request(`/blogposts/${id}`, { signal })
export const createBlogpost = (data) => request('/blogposts', { method: 'POST', body: data })
export const updateBlogpost = (id, data) => request(`/blogposts/${id}`, { method: 'PUT', body: data })
export const deleteBlogpost = (id) => request(`/blogposts/${id}`, { method: 'DELETE' })