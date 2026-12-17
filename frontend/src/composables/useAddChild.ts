import { useFetch } from "./useFetch";
import type { Child } from "@/types";

const { request } = useFetch();
export const children = await request<Child[]>('/children') ;