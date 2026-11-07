const API_BASE_URL = "http://localhost:5286";

export type Restaurant = {
    id: string;
    name: string;
    cuisine: string;
    address: string;
    isOpen: boolean;
};

export async function getRestaurants(): Promise<Restaurant[]> {
    const response = await fetch(`${API_BASE_URL}/restaurants`)
    
    if (!response.ok) {
        throw new Error(`failed to get restaurants (${response.status})`);
    }

    return response.json();
}
    
    
    