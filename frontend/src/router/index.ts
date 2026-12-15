import { createRouter, createWebHistory, type RouteRecordRaw } from "vue-router";
import DashboardView from "../pages/DashboardView.vue";
import ListView from "../pages/ListView.vue";
import ProfileDetailView from "../pages/ProfileDetailView.vue";
import AddChildView from "../pages/AddChildView.vue";

const routes : readonly RouteRecordRaw[] = [
    { path: "/", name: "Dashboard", component: DashboardView },
    { path: "/profile", name: "Profile", component: ProfileDetailView },
    { path: "/list", name: "List", component: ListView },
    { path: "/addchild", name: "AddChild", component: AddChildView }
]

export const router = createRouter({
    history: createWebHistory(),
    routes
})