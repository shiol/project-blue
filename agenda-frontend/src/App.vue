<template>
  <div>
    <div class="flex justify-end p-2">
      <Button 
        v-if="estaLogado" 
        label="Logout" 
        severity="secondary" 
        @click="logout" />
    </div>
    <router-view />
  </div>
</template>

<script setup>
import { useRouter } from "vue-router";
import { computed } from "vue";

const router = useRouter();

const estaLogado = computed(() => !!localStorage.getItem("token"));

const logout = () => {
  localStorage.removeItem("token");
  router.push("/login");
};
</script>
