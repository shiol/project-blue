<template>
  <DataTable :value="data" :paginator="true" :rows="5" responsiveLayout="scroll">
    <Column v-for="col in columns" :key="col.field" :field="col.field" :header="col.header" />
    <Column header="Ações" bodyClass="text-center">
      <template #body="slotProps">
        <Button icon="pi pi-pencil" text @click="$emit('edit', slotProps.data)" />
        <Button icon="pi pi-trash" text severity="danger" @click="$emit('delete', slotProps.data)" />
      </template>
    </Column>
  </DataTable>
</template>

<script setup>
import DataTable from "primevue/datatable";
import Column from "primevue/column";
import Button from "primevue/button";

const props = defineProps({
  data: { type: Array, required: true },
  columns: { type: Array, required: true },
});
defineEmits(["edit", "delete"]);
</script>
