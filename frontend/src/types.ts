export type Child = {
    id: string,
    name: string,
    points: number,
    good: boolean | null,
    wishlist: WishItem[]
}

export type WishItem = {
    id: string,
    name: string,
    priority: 1 | 2 | 3,
    amount: number | 1,
    description?: string
}