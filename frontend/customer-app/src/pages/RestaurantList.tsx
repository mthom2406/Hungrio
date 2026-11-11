import { useEffect, useState } from "react";
import { Link } from "react-router";
import { getRestaurants, type Restaurant} from "../api";

export default function RestaurantList() {
    const [restaurants, setRestaurants] = useState<Restaurant[]>([]);
    const [error, setError] = useState<string | null>(null);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        getRestaurants()
            .then(setRestaurants)
            .catch((e: Error) => setError(e.message))
            .finally(() => setLoading(false));
    }, []);

    if (loading) {
        return <p>Loading restaurants...</p>
    }

    if (error) {
        return <p>Something went wrong {error}</p>;
    }

    return (
        <main>
            <h1>Hungrio</h1>
            <ul>
                {restaurants.map((restaurant) => (
                    <li key={restaurant.id}>
                        <Link to={`/restaurants/${restaurant.id}`}>
                            <strong>{restaurant.name}</strong>
                        </Link>{" "}
                        . {restaurant.cuisine} · {restaurant.address}{" "}
                        {restaurant.isOpen ? "🟢Open" : "🔴Closed"}
                    </li>
                ))}
            </ul>
        </main>
    );
}


                   
