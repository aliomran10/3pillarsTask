<template>
  <Teleport to="body">
    <div class="overlay" @mousedown.self="$emit('cancel')">
      <div class="modal" role="alertdialog" aria-modal="true">
        <div class="icon-wrap">
          <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none"
               stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <polyline points="3 6 5 6 21 6"/>
            <path d="M19 6l-1 14a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2L5 6"/>
            <path d="M10 11v6M14 11v6"/>
            <path d="M9 6V4a1 1 0 0 1 1-1h4a1 1 0 0 1 1 1v2"/>
          </svg>
        </div>
        <h3>Delete Employee</h3>
        <p>
          Are you sure you want to delete
          <strong>{{ employee?.fullName }}</strong>?
          This action cannot be undone.
        </p>
        <p v-if="deleteError" class="delete-error">{{ deleteError }}</p>
        <div class="actions">
          <button class="btn btn-cancel" @click="$emit('cancel')" :disabled="deleting">
            Cancel
          </button>
          <button class="btn btn-confirm" @click="handleConfirm" :disabled="deleting">
            {{ deleting ? 'Deleting…' : 'Delete' }}
          </button>
        </div>
      </div>
    </div>
  </Teleport>
</template>

<script setup>
import { ref } from 'vue'
import { employeeService } from '../services/employeeService'

const props = defineProps({
  employee: { type: Object, required: true }
})

const emit = defineEmits(['cancel', 'deleted'])

const deleting = ref(false)
const deleteError = ref('')

async function handleConfirm() {
  deleting.value = true
  deleteError.value = ''
  try {
    await employeeService.delete(props.employee.id)
    emit('deleted')
  } catch {
    deleteError.value = 'Failed to delete employee. Please try again.'
  } finally {
    deleting.value = false
  }
}
</script>

<style scoped>
.overlay {
  position: fixed;
  inset: 0;
  background: rgba(0, 0, 0, 0.45);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 1000;
  padding: 1rem;
}

.modal {
  background: #fff;
  border-radius: 12px;
  padding: 2rem 1.75rem;
  width: 100%;
  max-width: 400px;
  text-align: center;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.18);
}

.icon-wrap {
  width: 52px;
  height: 52px;
  background: #fee2e2;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  margin: 0 auto 1rem;
  color: #ef4444;
}

.icon-wrap svg { width: 24px; height: 24px; }

h3 {
  margin: 0 0 0.5rem;
  font-size: 1.1rem;
  font-weight: 600;
  color: #111827;
}

p {
  margin: 0 0 1.5rem;
  font-size: 0.9rem;
  color: #6b7280;
  line-height: 1.5;
}

.delete-error {
  margin: 0 0 1rem;
  padding: 0.5rem 0.75rem;
  background: #fef2f2;
  border: 1px solid #fecaca;
  border-radius: 8px;
  color: #dc2626;
  font-size: 0.85rem;
}

.actions {
  display: flex;
  gap: 0.75rem;
  justify-content: center;
}

.btn {
  padding: 0.55rem 1.5rem;
  border: none;
  border-radius: 8px;
  font-size: 0.9rem;
  font-weight: 500;
  cursor: pointer;
  transition: opacity 0.15s;
}
.btn:disabled { opacity: 0.6; cursor: not-allowed; }
.btn-cancel  { background: #f3f4f6; color: #374151; }
.btn-cancel:hover:not(:disabled) { background: #e5e7eb; }
.btn-confirm { background: #ef4444; color: #fff; }
.btn-confirm:hover:not(:disabled) { background: #dc2626; }
</style>
