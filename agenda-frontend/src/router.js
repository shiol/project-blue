import { createRouter, createWebHistory } from "vue-router";
import Login from "./views/Login.vue";
import Contatos from "./views/Contatos.vue";
import ContatoForm from "./views/ContatoForm.vue";

const routes = [
  { path: "/", redirect: "/login" },
  { path: "/login", component: Login },
  { path: "/contatos", component: Contatos },
  { path: "/contato/:id?", component: ContatoForm }
];

export default createRouter({
  history: createWebHistory(),
  routes,
});
