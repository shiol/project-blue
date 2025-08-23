<template>
  <div class="p-4">
    <div class="grid gap-3">
      <div class="p-field">
        <label for="nome">Nome</label>
        <InputText id="nome" v-model="model.nome" />
      </div>

      <div class="p-field">
        <label for="email">Email</label>
        <InputText id="email" v-model="model.email" />
      </div>

      <div class="p-field">
        <label for="telefone">Telefone</label>
        <InputText id="telefone" v-model="model.telefone" />
      </div>
    </div>

    <div class="flex justify-end gap-2 mt-4 padding-top-2 border-top">
      <Button label="Salvar" icon="pi pi-check" @click="salvar" />
      <Button label="Cancelar" icon="pi pi-times" severity="secondary" @click="$emit('cancelar')" />
    </div>
  </div>
</template>

<script setup>
import { reactive, watch } from "vue";
import InputText from "primevue/inputtext";
import Button from "primevue/button";

const props = defineProps({
  contato: { type: Object, default: () => ({}) },
});

const emit = defineEmits(["salvar", "cancelar"]);
const model = reactive({ ...props.contato });

watch(
  () => props.contato,
  (novo) => Object.assign(model, novo)
);

const salvar = () => emit("salvar", { ...model });
</script>

<style scoped>
/* Ajuste de espaçamento e largura dos campos para melhor alinhamento */
.p-field {
  display: flex;
  flex-direction: column;
}
</style>