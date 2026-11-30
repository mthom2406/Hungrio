const API_BASE_URL = "http://localhost:5286";

export type Restaurant = {
    id: string;
    name: string;
    cuisine: string;
    address: string;
    isOpen: boolean;
};

export type MenuItem = {
    id: string;
    restaurantId: string;
    name: string;
    description: string;
    price: number;
    isAvailable: boolean;
};

export async function getRestaurants(): Promise<Restaurant[]> {
    const response = await fetch(`${API_BASE_URL}/restaurants`);
    if (!response.ok) {
        throw new Error(`Failed to get restaurants (${response.status})`);
    }
    return response.json();
}

export async function getRestaurant(id: string): Promise<Restaurant> {
    const response = await fetch(`${API_BASE_URL}/restaurants/${id}`);
    if (!response.ok) {
        throw new Error(`Failed to get restaurant (${response.status})`);
    }
    return response.json();
}

export async function getMenu(restaurantId: string): Promise<MenuItem[]> {
    const response = await fetch(`${API_BASE_URL}/restaurants/${restaurantId}/menu-items`);
    if (!response.ok) {
        throw new Error(`Failed to get menu (${response.status})`);
    }
    return response.json();
}

export type OrderItem = {
    id: string;
    menuItemId: string;
    name: string;
    unitPrice: number;
    quantity: number;
};

export type Order = {
    id: string;
    restaurantId: string;
    status: string;
    total: number;
    PlacedAt: string;
    items : OrderItem[];
};

export type PlaceOrderLine = {
    menuItemId: string;
    quantity: number;
};

export async function placeOrder(restaurantId: string, items: PlaceOrderLine[]): Promise<Order> {
    const response = await fetch(`${API_BASE_URL}/orders`, {
        method: 'POST',
        headers: {"Content-Type": "application/json"},
        body: JSON.stringify({restaurantId, items}),
    });
    if (!response.ok) {
        const problem = await response.json().catch(() => null);
        throw new Error(problem?.detail ?? problem.title ?? `Failed to place order (${response.status})`);
    }
    return response.json();
}

export async function getOrder(id: string): Promise<Order> {
    const response = await fetch(`${API_BASE_URL}/orders/${id}`);
    if (!response.ok) {
        throw new Error(`Failed to get order (${response.status})`);
    }
    return response.json();
    
}