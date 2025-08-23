import { mount } from "@vue/test-utils";
import Contatos from "../src/views/ContatosView.vue";

test("renderiza título Contatos", () => {
  const wrapper = mount(Contatos, {
    global: {
      stubs: ["Button", "DataTable", "Column"],
    },
  });

  expect(wrapper.text()).toContain("Contatos");
});
