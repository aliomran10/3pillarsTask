<template>
  <div class="page">
    <div class="page-header">
      <div>
        <h1>Employee Management</h1>
        <p class="subtitle">Manage your team members</p>
      </div>
      <button class="btn btn-primary" @click="openAdd">+ Add Employee</button>
    </div>

    <div class="toolbar">
      <div class="search-group">
        <svg class="search-icon" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"
             fill="none" stroke="currentColor" stroke-width="2">
          <circle cx="11" cy="11" r="8"/>
          <line x1="21" y1="21" x2="16.65" y2="16.65"/>
        </svg>
        <input
          v-model="searchQuery"
          type="search"
          placeholder="Search by name or email…"
          class="search-input"
        />
      </div>

      <select v-model="selectedDept" @change="fetchEmployees" class="dept-filter">
        <option value="">All Departments</option>
        <option v-for="d in departments" :key="d" :value="d">{{ d }}</option>
      </select>

      <span class="count">{{ employees.length }} employee{{ employees.length !== 1 ? 's' : '' }}</span>
    </div>

    <div v-if="fetchError" class="fetch-error">
      Failed to load employees. <button @click="fetchEmployees">Retry</button>
    </div>

    <EmployeeTable
      :employees="employees"
      :loading="loading"
      @edit="openEdit"
      @delete="openDelete"
    />

    <AddEditEmployeeModal
      v-if="showModal"
      :employee="selectedEmployee"
      @close="closeModal"
      @saved="onSaved"
    />

    <DeleteConfirmModal
      v-if="showDeleteModal"
      :employee="selectedEmployee"
      @cancel="closeModal"
      @deleted="onDeleted"
    />
  </div>
</template>

<script setup>
import { ref, watch, onMounted } from 'vue'
import EmployeeTable from '../components/EmployeeTable.vue'
import AddEditEmployeeModal from '../components/AddEditEmployeeModal.vue'
import DeleteConfirmModal from '../components/DeleteConfirmModal.vue'
import { employeeService } from '../services/employeeService'

const departments = [
  'Engineering', 'Human Resources', 'Finance', 'Marketing',
  'Sales', 'Operations', 'Legal', 'Customer Support'
]

const employees      = ref([])
const loading        = ref(false)
const fetchError     = ref(false)
const searchQuery    = ref('')
const selectedDept   = ref('')
const showModal      = ref(false)
const showDeleteModal = ref(false)
const selectedEmployee = ref(null)

let searchTimer = null

async function fetchEmployees() {
  loading.value = true
  fetchError.value = false
  try {
    const { data } = await employeeService.getAll(searchQuery.value, selectedDept.value)
    employees.value = data
  } catch {
    fetchError.value = true
  } finally {
    loading.value = false
  }
}

// watch covers typing, paste, programmatic clear, and the browser X button on type="search"
watch(searchQuery, () => {
  clearTimeout(searchTimer)
  searchTimer = setTimeout(fetchEmployees, 350)
})

function openAdd() {
  selectedEmployee.value = null
  showModal.value = true
}

function openEdit(emp) {
  selectedEmployee.value = emp
  showModal.value = true
}

function openDelete(emp) {
  selectedEmployee.value = emp
  showDeleteModal.value = true
}

function closeModal() {
  showModal.value = false
  showDeleteModal.value = false
  selectedEmployee.value = null
}

async function onSaved() {
  closeModal()
  await fetchEmployees()
}

async function onDeleted() {
  closeModal()
  await fetchEmployees()
}

onMounted(fetchEmployees)
</script>

<style scoped>
.page {
  max-width: 1200px;
  margin: 0 auto;
  padding: 2rem 1.5rem;
}

.page-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 1.75rem;
  flex-wrap: wrap;
  gap: 1rem;
}

.page-header h1 {
  margin: 0 0 0.25rem;
  font-size: 1.6rem;
  font-weight: 700;
  color: #111827;
}

.subtitle {
  margin: 0;
  font-size: 0.9rem;
  color: #6b7280;
}

.toolbar {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  margin-bottom: 1.25rem;
  flex-wrap: wrap;
}

.search-group {
  position: relative;
  flex: 1;
  min-width: 220px;
  max-width: 380px;
}

.search-icon {
  position: absolute;
  left: 0.75rem;
  top: 50%;
  transform: translateY(-50%);
  width: 16px;
  height: 16px;
  color: #9ca3af;
  pointer-events: none;
}

.search-input {
  width: 100%;
  padding: 0.55rem 0.75rem 0.55rem 2.25rem;
  border: 1px solid #d1d5db;
  border-radius: 8px;
  font-size: 0.9rem;
  color: #111827;
  background: #fff;
  box-sizing: border-box;
}
.search-input:focus {
  outline: none;
  border-color: #3b82f6;
  box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.15);
}

.dept-filter {
  padding: 0.55rem 0.75rem;
  border: 1px solid #d1d5db;
  border-radius: 8px;
  font-size: 0.9rem;
  color: #374151;
  background: #fff;
  cursor: pointer;
}
.dept-filter:focus {
  outline: none;
  border-color: #3b82f6;
}

.count {
  font-size: 0.85rem;
  color: #6b7280;
  white-space: nowrap;
  margin-left: auto;
}

.fetch-error {
  padding: 0.75rem 1rem;
  margin-bottom: 1rem;
  background: #fef2f2;
  border: 1px solid #fecaca;
  border-radius: 8px;
  color: #dc2626;
  font-size: 0.875rem;
}

.fetch-error button {
  background: none;
  border: none;
  color: #2563eb;
  cursor: pointer;
  text-decoration: underline;
  font-size: inherit;
  padding: 0;
  margin-left: 0.4rem;
}

.btn {
  padding: 0.6rem 1.25rem;
  border: none;
  border-radius: 8px;
  font-size: 0.9rem;
  font-weight: 500;
  cursor: pointer;
  white-space: nowrap;
  transition: background 0.15s;
}

.btn-primary { background: #3b82f6; color: #fff; }
.btn-primary:hover { background: #2563eb; }
</style>
