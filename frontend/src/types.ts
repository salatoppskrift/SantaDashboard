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
    amount: number | 1,
    description?: string
}