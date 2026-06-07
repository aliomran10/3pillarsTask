<template>
  <div class="table-wrapper">
    <div v-if="loading" class="state-msg">Loading employees...</div>
    <div v-else-if="employees.length === 0" class="state-msg">No employees found.</div>
    <table v-else class="emp-table">
      <thead>
        <tr>
          <th>Full Name</th>
          <th>Department</th>
          <th>Mobile Number</th>
          <th>Email</th>
          <th>Date of Birth</th>
          <th>Actions</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="emp in employees" :key="emp.id">
          <td>{{ emp.fullName }}</td>
          <td><span class="badge">{{ emp.department }}</span></td>
          <td>{{ emp.mobileNumber }}</td>
          <td>{{ emp.email }}</td>
          <td>{{ formatDate(emp.dateOfBirth) }}</td>
          <td class="actions">
            <button class="btn btn-edit" @click="$emit('edit', emp)">Edit</button>
            <button class="btn btn-delete" @click="$emit('delete', emp)">Delete</button>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<script setup>
defineProps({
  employees: { type: Array, required: true },
  loading:   { type: Boolean, default: false }
})

defineEmits(['edit', 'delete'])

function formatDate(dateStr) {
  if (!dateStr) return ''
  const [y, m, d] = dateStr.split('-')
  return `${d}/${m}/${y}`
}
</script>

<style scoped>
.table-wrapper { overflow-x: auto; }

.state-msg {
  text-align: center;
  padding: 2rem;
  color: #6b7280;
  font-size: 0.95rem;
}

.emp-table {
  width: 100%;
  border-collapse: collapse;
  font-size: 0.9rem;
}

.emp-table th,
.emp-table td {
  padding: 0.75rem 1rem;
  text-align: left;
  border-bottom: 1px solid #e5e7eb;
}

.emp-table th {
  background: #f9fafb;
  font-weight: 600;
  color: #374151;
  font-size: 0.8rem;
  text-transform: uppercase;
  letter-spacing: 0.04em;
}

.emp-table tbody tr:hover { background: #f0f9ff; }

.badge {
  display: inline-block;
  padding: 0.2rem 0.6rem;
  border-radius: 999px;
  background: #e0f2fe;
  color: #0369a1;
  font-size: 0.78rem;
  font-weight: 500;
}

.actions { display: flex; gap: 0.5rem; }

.btn {
  padding: 0.3rem 0.75rem;
  border: none;
  border-radius: 6px;
  cursor: pointer;
  font-size: 0.82rem;
  font-weight: 500;
  transition: opacity 0.15s;
}
.btn:hover { opacity: 0.85; }
.btn-edit   { background: #3b82f6; color: #fff; }
.btn-delete { background: #ef4444; color: #fff; }
</style>
