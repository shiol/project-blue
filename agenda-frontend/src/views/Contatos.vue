<template>
  <div class="p-4">
    <h3>Contatos</h3>

    <Button label="Novo Contato" class="mb-3" @click="novo" />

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
              @click="editar(slotProps.data.id)" 
            />
            <Button 
              label="Del" 
              severity="danger" 
              size="small" 
              @click="deletar(slotProps.data.id)" 
            />
          </div>
        </template>
      </Column>
    </DataTable>
  </div>
</template>

<script setup>
import { ref, onMounted } from "vue";
import { useRouter } from "vue-router";
import api from "../api";

const contatos = ref([]);
const router = useRouter();

const carregar = async () => {
  const { data } = await api.get("/Contatos");
  contatos.value = data;
};

const deletar = async (id) => {
  if (confirm("Tem certeza que deseja excluir?")) {
    await api.delete(`/Contatos/${id}`);
    await carregar();
  }
};

const novo = () => router.push("/contato");
const editar = (id) => router.push(`/contato/${id}`);

onMounted(carregar);
</script>
