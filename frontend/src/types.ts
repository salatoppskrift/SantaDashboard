export interface Child {
    id: string,
    age: number,
    name: string,
    country: string,
    points: number,
    good: boolean | null,
    wishlist: WishItem[]
}

interface HasChildId {
    childId: string
}

export interface Happening extends HasChildId {
    id: string,
    name: string,
    date: `${number}-${number}-${number}`,
    points: number,
    description?: string
}

export interface WishItem extends HasChildId {
    id: string,
    name: string,
    priority: 1 | 2 | 3,
    amount: number | 1,
    description?: string,
    childId: string
}
