<template>
  <div class="logout"><form @submit.prevent="handleLogout"><button type="submit" class="btn-submit">Logout</button></form></div>
  <div class="todo-dashboard">
    <h1>ToDo Dashboard</h1>

    <div class="todo-container">
      <table class="todo-table">
        <thead>
          <tr>
            <th hidden>Id</th>
            <th>Status</th>
            <th>Title</th>
            <th>Due Date</th>
            <th>Description</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="(todo, index) in toDos" :key="todo.id">
            <td hidden>
              <span>{{ todo.id }}</span>
            </td>
            <td>
              <input v-if="todo.isEditing" type="checkbox" v-model="todo.completionStatus" />
              <span v-else>{{ todo.completionStatus ? 'Done' : 'Not Done' }}</span>
            </td>
            <td>
              <input v-if="todo.isEditing"
                     v-model="todo.title"
                     type="text"
                     class="input-field" />
              <span v-else>{{ todo.title }}</span>
            </td>
            <td>
              <input v-if="todo.isEditing"
                     v-model="todo.dueDate"
                     type="datetime-local"
                     class="input-field" />
              <span v-else>{{ todo.dueDate }}</span>
            </td>
            <td>
              <textarea v-if="todo.isEditing"
                        v-model="todo.description"
                        class="textarea-field"></textarea>
              <span v-else>{{ todo.description }}</span>
            </td>
            <td>
              <button v-if="todo.isEditing"
                      @click="handleUpdateToDo(todo)"
                      class="btn btn-save">
                Save
              </button>
              <button v-else
                      @click="toggleEditMode(index)"
                      class="btn btn-edit">
                Edit
              </button>
              <button @click="handleDeleteToDo(todo.id)"
                      class="btn btn-delete">
                Delete
              </button>
            </td>
          </tr>

          <tr v-if="showNewToDoRow">
            <td hidden>
            </td>
            <td>
              <select v-model="newToDo.completionStatus" class="select-field">
                <option value="in-progress">In Progress</option>
                <option value="completed">Completed</option>
              </select>
            </td>
            <td>
              <input v-model="newToDo.title"
                     type="text"
                     placeholder="Enter title"
                     class="input-field" />
            </td>
            <td>
              <input v-model="newToDo.dueDate"
                     type="datetime-local"
                     :min="minDateTimeNow"
                     class="input-field" />
            </td>
            <td>
              <textarea v-model="newToDo.description"
                        placeholder="Enter description"
                        class="textarea-field"></textarea>
            </td>
            <td>
              <button @click="handleCreateToDo" class="btn btn-save">Save</button>
              <button @click="cancelNewTodo" class="btn btn-cancel">Cancel</button>
            </td>
          </tr>
        </tbody>
      </table>

      <div class="add-button-container">
        <button v-if="!showNewToDoRow"
                @click="showNewToDoRow = true"
                class="btn btn-add">
          Add New Item
        </button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
  import { ref, reactive, onMounted, computed } from 'vue'
  import type { ToDoModel, NewToDo } from '@/stores/todo'
  import { getAllToDos, createToDo, deleteToDo, editToDo } from '@/stores/todo'
  import { useRouter } from 'vue-router'
  import { useAuthStore } from '@/stores/auth'
  import dayjs from 'dayjs'

  const router = useRouter()
  const authStore = useAuthStore()

  const handleLogout = async () => {
    try {
      await authStore.logout()

      router.push('/')

    } catch (error) {
      if (error instanceof Error) {
        errorMessage.value = error.message || 'Server connection failed.'
      }
      else {
        errorMessage.value = String(error);
      }
    }
  }

  const toDos = ref<ToDoModel[]>([]);
  const errorMessage = ref('')

      onMounted(async () => {
        try {
          toDos.value = await getAllToDos()
        } catch (err) {
          errorMessage.value = 'Failed to fetch toDos'
          console.error(err)
        }
      })

  const newToDo = reactive({
    title: '',
    dueDate: '',
    completionStatus: false,
    description: ''
  })

  const showNewToDoRow = ref(false)

  const toggleEditMode = (index: number): void => {
    if (toDos.value[index]) {
      toDos.value[index].isEditing = true
    }
  }

  const handleUpdateToDo = async (editedToDo: ToDoModel): Promise<void> => {

    const todo: NewToDo = {
      Id: editedToDo.id,
      Title: editedToDo.title,
      DueDateUTC: editedToDo.dueDate === ""  || editedToDo.dueDate === null ? null : new Date(editedToDo.dueDate).toISOString(),
      CompletionStatus: editedToDo.completionStatus,
      Description: editedToDo.description
    }

    let result = await editToDo(editedToDo)
    toDos.value = await getAllToDos()
  }

  const handleDeleteToDo = async (toDoId: number): Promise<void> => {
    let result = await deleteToDo(toDoId)
    toDos.value = await getAllToDos()
  }

  const handleCreateToDo = async (): Promise<void> => {
    if (newToDo.title.trim() === '') return

    const todo: NewToDo = {
      Id: 0,
      Title: newToDo.title,
      DueDateUTC: newToDo.dueDate === "" ? null : new Date(newToDo.dueDate).toISOString(),
      CompletionStatus: newToDo.completionStatus,
      Description: newToDo.description
    }
    
    try {
      let result = await createToDo(todo)
      toDos.value = await getAllToDos()

      showNewToDoRow.value = false

      newToDo.title = ''
      newToDo.dueDate = ''
      newToDo.completionStatus = false
      newToDo.description = ''
    } catch (err) {
      errorMessage.value = 'Failed to create new to do item'
      console.error(err)
    }
  }

  const cancelNewTodo = (): void => {
    newToDo.title = ''
    newToDo.dueDate = ''
    newToDo.completionStatus = false
    newToDo.description = ''

    showNewToDoRow.value = false
  }

  const minDateTimeNow = computed(() => {
    const nowFormatted: string= dayjs().format('YYYY-MM-DDTHH:mm')
    return nowFormatted
  })

</script>
