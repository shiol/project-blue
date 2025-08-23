<template>
  <div class="p-4 flex flex-column gap-3" style="max-width:300px;margin:auto;margin-top:100px;">
    <h3>Login</h3>
    <InputText v-model="email" placeholder="Email" />
    <InputText v-model="senha" type="password" placeholder="Senha" />
    <Button label="Entrar" @click="login" />
  </div>
</template>

<script setup>
import api from "../api";
import { useRouter } from "vue-router";
import { ref } from "vue";

const email = ref("");
const senha = ref("");
const router = useRouter();

const login = async () => {
  try {
    const { data } = await api.post("/Auth/login", {
      email: email.value,
      senha: senha.value,
    });

    // ⚠️ Ajuste aqui conforme a resposta real da sua API
    localStorage.setItem("token", data.token);

    router.push("/contatos");
  } catch (err) {
    alert("Login falhou");
    console.error(err);
  }
};
</script>
