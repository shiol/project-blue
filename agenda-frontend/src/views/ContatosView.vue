<template>
  <div class="p-4">
    <h3>Contatos</h3>

    <Button label="Novo Contato" class="mb-3" @click="novo" icon="pi pi-plus" />

    <DataTable :value="contatos" responsiveLayout="scroll">
      <Column field="id" header="Id" />
      <Column field="nome" header="Nome" />
      <Column field="email" header="Email" />
      <Column field="telefone" header="Telefone" />

      <Column header="Ações">
        <template #body="slotProps">
          <div class="flex gap-2">
            <Button 
              label="Editar" 
              size="small" 
              icon="pi pi-pencil" 
              class="p-button-warning" 
              @click="editar(slotProps.data.id)" 
            />
            <Button 
              label="Del" 
              size="small" 
              icon="pi pi-trash" 
              class="p-button-danger" 
              @click="deletar(slotProps.data.id)" 
            />
          </div>
        </template>
      </Column>
    </DataTable>

    <Dialog v-model:visible="exibirForm" modal header="Contato">
      <ContatoForm :contato="contatoAtual" @salvar="salvar" @cancelar="cancelar" />
    </Dialog>
  </div>
</template>

<script setup>
import { ref, onMounted } from "vue";
import api from "../api";
import Button from "primevue/button";
import DataTable from "primevue/datatable";
import Column from "primevue/column";
import Dialog from "primevue/dialog";
import ContatoForm from "../components/ContatoForm.vue";

const contatos = ref([]);
const exibirForm = ref(false);
const contatoAtual = ref({});

const carregar = async () => {
  const { data } = await api.get("/Contatos");
  contatos.value = data;
};

onMounted(carregar);

const novo = () => {
  contatoAtual.value = { nome: "", email: "", telefone: "" };
  exibirForm.value = true;
};

const editar = (id) => {
  const contato = contatos.value.find((c) => c.id === id);
  contatoAtual.value = { ...contato };
  exibirForm.value = true;
};

const deletar = async (id) => {
  if (confirm("Tem certeza que deseja excluir?")) {
    await api.delete(`/Contatos/${id}`);
    carregar();
  }
};

const salvar = async (contato) => {
  if (contato.id) {
    await api.put(`/Contatos/${contato.id}`, contato);
  } else {
    await api.post("/Contatos", contato);
  }
  exibirForm.value = false;
  carregar();
};

const cancelar = () => (exibirForm.value = false);
</script>
