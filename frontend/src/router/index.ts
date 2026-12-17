import { createRouter, createWebHistory, type RouteRecordRaw } from "vue-router";
import HomeView from "../pages/HomeView.vue";
import DashboardView from "@/pages/DashboardView.vue";
import ProfileDetailView from "../pages/ProfileDetailView.vue";
import NotFoundView from "@/pages/NotFoundView.vue";

const routes : readonly RouteRecordRaw[] = [
    { path: "/", name: "Dashboard", component: HomeView },
    { path: "/apitest", name: "ApiTest", component: DashboardView },
    { path: "/profile", name: "Profile", component: ProfileDetailView },
    { path: "/list", name: "List", component: () => import("../pages/ListView.vue") },
    { path: "/addchild", name: "AddChild", component: () => import("../pages/AddChildView.vue") },
    { path: "/children/:id", name: "child", component: () => import("../pages/ProfileDetailView.vue"), props: true },
    { path: "/addHappening/:id", name: "happening", component: () => import("../pages/AddHappening.vue"), props: true },
    { path: '/:pathMatch(.*)*', component: NotFoundView }
]

export const router = createRouter({
    history: createWebHistory(),
    routes
})