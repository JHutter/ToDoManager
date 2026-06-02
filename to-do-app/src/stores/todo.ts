import axios from 'axios'
import { isAxiosError, AxiosError } from 'axios'

export interface ToDoModel {
  id: number
  title: string
  dueDate: string
  completionStatus: boolean
  description: string
  isEditing: boolean
}

export interface ToDo {
  id: number
  title: string
  dueDateUTC: string
  completionStatus: boolean
  description: string
  isEditing: false
}

export interface NewToDo {
  Id: number
  Title: string
  DueDateUTC: string | null
  CompletionStatus: boolean
  Description: string | null
}

const TODOS_URL = import.meta.env.VITE_TODOS_PATH
const api = axios.create({
  baseURL: import.meta.env.VITE_TODO_API_URL,
  headers: {
    'Content-Type': 'application/json'
  }
});

api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem(import.meta.env.VITE_LOCALSTORAGE_AUTH_TOKEN_KEY);

    if (token) {
      config.headers['Authorization'] = `Bearer ${token}`;
    }
    return config;
  },
  (error) => {
    const axiosError = error as AxiosError;
    console.log("where am i")
    if (axiosError.response && axiosError.response.status === 401) {
      console.log("unauthorized")
      localStorage.removeItem(import.meta.env.VITE_LOCALSTORAGE_AUTH_TOKEN_KEY)
      delete axios.defaults.headers.common['Authorization']
    }

    return Promise.reject(error);
  }
);

export const getAllToDos = async (): Promise<ToDoModel[]> => {
  try {
    console.log("loading todos")
    const response = await api.get(TODOS_URL)
    return response.data.map((toDo: ToDo) => getToDoAsLocalToDo(toDo))
  } catch (error) {
    return Promise.reject(error);
  }
}

export const getToDoAsLocalToDo = (toDo: ToDo): ToDoModel => { 
  const localDueDateTime: Date = new Date(toDo.dueDateUTC)
  const toDoAsModel: ToDoModel = {
  id: toDo.id,
  title: toDo.title,
    dueDate: !toDo.dueDateUTC ? "":  localDueDateTime.toLocaleString(),
  completionStatus: toDo.completionStatus,
  description: toDo.description,
  isEditing: false
};

return toDoAsModel;
}

export const createToDo = async (toDo: NewToDo): Promise<number> => {
  try {
    const response = await api.post(TODOS_URL, JSON.stringify(toDo))
    return response.data as number
  } catch (error) {
    console.error('Error creating todo:', error)
    throw error
  }
}

export const deleteToDo = async (toDoId: number): Promise<number> => {
  try {
    const response = await api.delete(TODOS_URL, { params: { toDoId: toDoId } })
    return response.data as number
  } catch (error) {
    console.error('Error creating todo:', error)
    throw error
  }
}

export const editToDo = async (toDo: ToDoModel): Promise<void> => {
  try {
    api.put(TODOS_URL, JSON.stringify(toDo))
  } catch (error) {
    console.error('Error creating todo:', error)
    throw error
  }
}
