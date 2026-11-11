import { useEffect, useState } from "react";
import { Link, useParams } from "react-router";
import { getMenu, getRestaurant, type MenuItem, type Restaurant } from "../api";

const formatPrice = (price: number) =>
    new Intl.NumberFormat("en-GB", { style: "currency", currency: "GBP" }).format(price);

export default function MenuPage() {
    const { restaurantId } = useParams();

    const [restaurant, setRestaurant] = useState<Restaurant | null>(null);
    const [menu, setMenu] = useState<MenuItem[]>([]);
    const [error, setError] = useState<string | null>(null);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        if (!restaurantId) {
            return;
        }

        Promise.all([getRestaurant(restaurantId), getMenu(restaurantId)])
            .then(([restaurantData, menuData]) => {
                setRestaurant(restaurantData);
                setMenu(menuData);
            })
            .catch((e: Error) => setError(e.message))
            .finally(() => setLoading(false));
    }, [restaurantId]);

    if (loading) {
        return <p>Loading menu…</p>;
    }

    if (error || !restaurant) {
        return (
            <main>
                <p>Something went wrong: {error ?? "Restaurant not found"}</p>
                <Link to="/">← Back to restaurants</Link>
            </main>
        );
    }

    return (
        <main>
            <Link to="/">← Back to restaurants</Link>
            <h1>{restaurant.name}</h1>
            <p>{restaurant.cuisine} · {restaurant.address}</p>

            {menu.length === 0 ? (
                <p>This restaurant has no menu items yet.</p>
            ) : (
                <ul>
                    {menu.map((item) => (
                        <li key={item.id}>
                            <strong>{item.name}</strong> · {formatPrice(item.price)}
                            <br />
                            <small>{item.description}</small>
                            {!item.isAvailable && <em> (sold out)</em>}
                        </li>
                    ))}
                </ul>
            )}
        </main>
    );
}