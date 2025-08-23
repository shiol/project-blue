import { createRouter, createWebHistory } from "vue-router";
import Login from "./views/LoginView.vue";
import Contatos from "./views/ContatosView.vue";
import ContatoForm from "./components/ContatoForm.vue";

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
