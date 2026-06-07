<template>
  <Teleport to="body">
    <div class="overlay" @mousedown.self="$emit('close')">
      <div class="modal" role="dialog" aria-modal="true">
        <div class="modal-header">
          <h2>{{ isEdit ? "Edit Employee" : "Add Employee" }}</h2>
          <button class="close-btn" @click="$emit('close')" aria-label="Close">
            &times;
          </button>
        </div>

        <form @submit.prevent="handleSubmit" novalidate>
          <div class="form-body">
            <div class="field">
              <label for="fullName">Full Name <span class="req">*</span></label>
              <input
                id="fullName"
                v-model.trim="form.fullName"
                type="text"
                :class="{ error: errors.fullName }"
                placeholder="e.g. Ali Omran"
              />
              <span v-if="errors.fullName" class="err-msg">{{
                errors.fullName
              }}</span>
            </div>

            <div class="field">
              <label for="department"
                >Department <span class="req">*</span></label
              >
              <select
                id="department"
                v-model="form.department"
                :class="{ error: errors.department }"
              >
                <option value="">-- Select Department --</option>
                <option v-for="dept in departments" :key="dept" :value="dept">
                  {{ dept }}
                </option>
              </select>
              <span v-if="errors.department" class="err-msg">{{
                errors.department
              }}</span>
            </div>

            <div class="field">
              <label for="mobileNumber"
                >Mobile Number <span class="req">*</span></label
              >
              <input
                id="mobileNumber"
                v-model.trim="form.mobileNumber"
                type="tel"
                :class="{ error: errors.mobileNumber }"
                placeholder="e.g. +20 1012345678"
              />
              <span v-if="errors.mobileNumber" class="err-msg">{{
                errors.mobileNumber
              }}</span>
            </div>

            <div class="field">
              <label for="email">Email <span class="req">*</span></label>
              <input
                id="email"
                v-model.trim="form.email"
                type="email"
                :class="{ error: errors.email }"
                placeholder="e.g. ali@example.com"
              />
              <span v-if="errors.email" class="err-msg">{{
                errors.email
              }}</span>
            </div>

            <div class="field">
              <label for="dateOfBirth">Date of Birth</label>
              <input
                id="dateOfBirth"
                v-model="form.dateOfBirth"
                type="date"
                :class="{ error: errors.dateOfBirth }"
                :max="maxDob"
              />
              <span v-if="errors.dateOfBirth" class="err-msg">{{
                errors.dateOfBirth
              }}</span>
            </div>
          </div>

          <div v-if="serverError" class="server-error">{{ serverError }}</div>

          <div class="modal-footer">
            <button
              type="button"
              class="btn btn-cancel"
              @click="$emit('close')"
            >
              Cancel
            </button>
            <button type="submit" class="btn btn-save" :disabled="submitting">
              {{ submitting ? "Saving…" : "Save" }}
            </button>
          </div>
        </form>
      </div>
    </div>
  </Teleport>
</template>

<script setup>
import { ref, reactive, computed, watch } from "vue";
import { employeeService } from "../services/employeeService";

const props = defineProps({
  employee: { type: Object, default: null },
});

const emit = defineEmits(["close", "saved"]);

const departments = [
  "Engineering",
  "Human Resources",
  "Finance",
  "Marketing",
  "Sales",
  "Operations",
  "Legal",
  "Customer Support",
];

const isEdit = computed(() => !!props.employee);

const today = new Date();
const maxDob = `${today.getFullYear() - 18}-${String(today.getMonth() + 1).padStart(2, "0")}-${String(today.getDate()).padStart(2, "0")}`;

const blankForm = () => ({
  fullName: "",
  department: "",
  mobileNumber: "",
  email: "",
  dateOfBirth: "",
});

const form = reactive(blankForm());
const errors = reactive({});
const submitting = ref(false);
const serverError = ref("");

watch(
  () => props.employee,
  (emp) => {
    Object.assign(
      form,
      emp ? { ...emp, dateOfBirth: emp.dateOfBirth } : blankForm(),
    );
    Object.keys(errors).forEach((k) => delete errors[k]);
    serverError.value = "";
  },
  { immediate: true },
);

function validate() {
  Object.keys(errors).forEach((k) => delete errors[k]);

  if (!form.fullName) errors.fullName = "Full name is required.";

  if (!form.department) errors.department = "Department is required.";

  if (!form.mobileNumber) {
    errors.mobileNumber = "Mobile number is required.";
  } else if (!/^\+?[\d\s\-()]{7,20}$/.test(form.mobileNumber)) {
    errors.mobileNumber = "Enter a valid mobile number.";
  }

  if (!form.email) {
    errors.email = "Email is required.";
  } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.email)) {
    errors.email = "Enter a valid email address.";
  }

  return Object.keys(errors).length === 0;
}

async function handleSubmit() {
  if (!validate()) return;
  submitting.value = true;
  serverError.value = "";

  const payload = {
    fullName: form.fullName,
    department: form.department,
    mobileNumber: form.mobileNumber,
    email: form.email,
    dateOfBirth: form.dateOfBirth || null,
  };

  try {
    if (isEdit.value) {
      await employeeService.update(props.employee.id, payload);
    } else {
      await employeeService.create(payload);
    }
    emit("saved");
  } catch (err) {
    if (err.response?.status === 409) {
      serverError.value = err.response.data?.message ?? "Email already exists.";
    } else if (err.response?.status === 400) {
      const data = err.response.data;
      if (data?.errors) {
        Object.entries(data.errors).forEach(([k, msgs]) => {
          errors[k.charAt(0).toLowerCase() + k.slice(1)] = msgs[0];
        });
      } else {
        serverError.value = "Validation failed. Please check your input.";
      }
    } else {
      serverError.value = "An unexpected error occurred. Please try again.";
    }
  } finally {
    submitting.value = false;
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
  width: 100%;
  max-width: 520px;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.18);
  display: flex;
  flex-direction: column;
  max-height: 90vh;
  overflow: hidden;
}

.modal-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 1.25rem 1.5rem;
  border-bottom: 1px solid #e5e7eb;
}

.modal-header h2 {
  margin: 0;
  font-size: 1.15rem;
  font-weight: 600;
  color: #111827;
}

.close-btn {
  background: none;
  border: none;
  font-size: 1.5rem;
  cursor: pointer;
  color: #6b7280;
  line-height: 1;
  padding: 0.1rem 0.3rem;
  border-radius: 4px;
}
.close-btn:hover {
  background: #f3f4f6;
}

.form-body {
  padding: 1.25rem 1.5rem;
  overflow-y: auto;
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.field {
  display: flex;
  flex-direction: column;
  gap: 0.3rem;
}

label {
  font-size: 0.85rem;
  font-weight: 500;
  color: #374151;
}

.req {
  color: #ef4444;
}

input,
select {
  padding: 0.55rem 0.75rem;
  border: 1px solid #d1d5db;
  border-radius: 8px;
  font-size: 0.9rem;
  color: #111827;
  background: #fff;
  transition:
    border-color 0.15s,
    box-shadow 0.15s;
  width: 100%;
  box-sizing: border-box;
}

input:focus,
select:focus {
  outline: none;
  border-color: #3b82f6;
  box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.15);
}

input.error,
select.error {
  border-color: #ef4444;
}

.err-msg {
  font-size: 0.78rem;
  color: #ef4444;
}

.server-error {
  margin: 0 1.5rem 0.75rem;
  padding: 0.6rem 0.9rem;
  background: #fef2f2;
  border: 1px solid #fecaca;
  border-radius: 8px;
  color: #dc2626;
  font-size: 0.85rem;
}

.modal-footer {
  padding: 1rem 1.5rem;
  border-top: 1px solid #e5e7eb;
  display: flex;
  justify-content: flex-end;
  gap: 0.75rem;
}

.btn {
  padding: 0.55rem 1.25rem;
  border: none;
  border-radius: 8px;
  font-size: 0.9rem;
  font-weight: 500;
  cursor: pointer;
  transition: opacity 0.15s;
}
.btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}
.btn-cancel {
  background: #f3f4f6;
  color: #374151;
}
.btn-cancel:hover {
  background: #e5e7eb;
}
.btn-save {
  background: #3b82f6;
  color: #fff;
}
.btn-save:hover:not(:disabled) {
  background: #2563eb;
}
</style>
