import { createRouter, createWebHistory, type RouteRecordRaw } from "vue-router";
import HomeView from "../pages/HomeView.vue";
import DashboardView from "@/pages/DashboardView.vue";
import ProfileDetailView from "../pages/ProfileDetailView.vue";

const routes : readonly RouteRecordRaw[] = [
    { path: "/", name: "Dashboard", component: HomeView },
    { path: "/apitest", name: "Dashboard", component: DashboardView },
    { path: "/profile", name: "Profile", component: ProfileDetailView },
    { path: "/list", name: "List", component: () => import("../pages/ListView.vue") },
    { path: "/addchild", name: "AddChild", component: () => import("../pages/AddChildView.vue") }
]

export const router = createRouter({
    history: createWebHistory(),
    routes
})