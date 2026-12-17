export type Child = {
    id: string,
    age: number,
    name: string,
    country: string,
    points: number,
    good: boolean | null,
    wishlist: WishItem[]
}

export type Happening = {
    id: string,
    name: string,
    date: `${number}-${number}-${number}`,
    points: number,
    description?: string
}

export type WishItem = {
    id: string,
    name: string,
    priority: 1 | 2 | 3,
    amount: number | 1,
    description?: string
}
