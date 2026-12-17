import type { Child, WishItem } from "./types";
import { v4 as uuidv4 } from 'uuid';

export const children : Child[] = [
    "Janne",
    "Bjørn",
    "Stein",
    "Sol",
    "Allesandro",
    "Jannike"
].map<Child>(name => {
    const points = Math.floor(Math.random() * 20) - 10;

    return {
        id: uuidv4(),
        age: 7,
        name,
        country: Math.floor(Math.random() * 2) === 1 ? "Norge" : "Irland",
        points,
        good: points === 0 
            ? null 
            : points > 0
                ? true 
                : false,
        wishlist: [ "Sykkel", "Bamse", "Tegnebrett", "Sysak", "Klatreutstyr" ]
            .filter((_,i,arr) => i > Math.floor(Math.random() * arr.length))
            .map<WishItem>(name => ({
                id: uuidv4(),
                name,
                priority: 1,
                amount: Math.floor(Math.random() * 10) + 1
            }))
}});