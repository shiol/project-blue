<template>
  <div class="p-4 flex flex-column gap-3" style="max-width:600px;">
    <h3>{{ id ? "Editar Contato" : "Novo Contato" }}</h3>

    <InputText v-model="contato.nome" placeholder="Nome" />
    <InputText v-model="contato.email" placeholder="Email" />
    <InputText v-model="contato.telefone" placeholder="Telefone" />

    <div class="flex gap-2">
      <Button label="Salvar" @click="salvar" />
      <Button label="Voltar" severity="secondary" @click="voltar" />
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from "vue";
import { useRouter, useRoute } from "vue-router";
import api from "../api";

const router = useRouter();
const route = useRoute();
const id = route.params.id;
const contato = ref({ nome: "", email: "", telefone: "" });

onMounted(async () => {
  if (id) {
    const { data } = await api.get(`/Contatos/${id}`);
    contato.value = data;
  }
});

const salvar = async () => {
  if (id) {
    await api.put(`/Contatos/${id}`, contato.value);
  } else {
    await api.post("/Contatos", contato.value);
  }
  router.push("/contatos");
};

const voltar = () => router.push("/contatos");
</script>
