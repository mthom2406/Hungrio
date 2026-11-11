import { useEffect, useState } from "react";
import { Link, useParams } from "react-router";
import {
    getMenu,
    getRestaurant,
    placeOrder,
    type MenuItem,
    type Order,
    type Restaurant,
} from "../api";

const formatPrice = (price: number) =>
    new Intl.NumberFormat("en-GB", { style: "currency", currency: "GBP" }).format(price);

export default function MenuPage() {
    const { restaurantId } = useParams();

    const [restaurant, setRestaurant] = useState<Restaurant | null>(null);
    const [menu, setMenu] = useState<MenuItem[]>([]);
    const [error, setError] = useState<string | null>(null);
    const [loading, setLoading] = useState(true);

    // Basket: menu item id -> quantity
    const [basket, setBasket] = useState<Record<string, number>>({});
    const [placing, setPlacing] = useState(false);
    const [orderError, setOrderError] = useState<string | null>(null);
    const [placedOrder, setPlacedOrder] = useState<Order | null>(null);

    useEffect(() => {
        if (!restaurantId) return;
        Promise.all([getRestaurant(restaurantId), getMenu(restaurantId)])
            .then(([restaurantData, menuData]) => {
                setRestaurant(restaurantData);
                setMenu(menuData);
            })
            .catch((e: Error) => setError(e.message))
            .finally(() => setLoading(false));
    }, [restaurantId]);

    function addToBasket(menuItemId: string) {
        setBasket((current) => ({
            ...current,
            [menuItemId]: (current[menuItemId] ?? 0) + 1,
        }));
    }

    function removeFromBasket(menuItemId: string) {
        setBasket((current) => {
            const updated = { ...current };
            const quantity = (updated[menuItemId] ?? 0) - 1;
            if (quantity <= 0) {
                delete updated[menuItemId];
            } else {
                updated[menuItemId] = quantity;
            }
            return updated;
        });
    }

    const basketLines = menu
        .filter((item) => basket[item.id])
        .map((item) => ({ item, quantity: basket[item.id] }));

    const basketTotal = basketLines.reduce(
        (sum, line) => sum + line.item.price * line.quantity,
        0
    );

    async function handlePlaceOrder() {
        if (!restaurantId) return;
        setPlacing(true);
        setOrderError(null);
        try {
            const order = await placeOrder(
                restaurantId,
                basketLines.map((line) => ({ menuItemId: line.item.id, quantity: line.quantity }))
            );
            setPlacedOrder(order);
            setBasket({});
        } catch (e) {
            setOrderError((e as Error).message);
        } finally {
            setPlacing(false);
        }
    }

    if (loading) {
        return <p>Loading menu...</p>;
    }

    if (error || !restaurant) {
        return (
            <main>
                <p>Couldn't load this restaurant: {error ?? "not found"}</p>
                <Link to="/">← Back to restaurants</Link>
            </main>
        );
    }

    if (placedOrder) {
        return (
            <main>
                <h1>Order placed!</h1>
                <p>Order number: {placedOrder.id}</p>
                <p>Status: {placedOrder.status}</p>
                <p>Total: {formatPrice(placedOrder.total)}</p>
                <Link to="/">← Back to restaurants</Link>
            </main>
        );
    }

    return (
        <main>
            <Link to="/">← Back to restaurants</Link>
            <h1>{restaurant.name}</h1>
            <p>{restaurant.cuisine} · {restaurant.address}</p>

            <h2>Menu</h2>
            {menu.length === 0 ? (
                <p>This restaurant hasn't added any menu items yet.</p>
            ) : (
                <ul>
                    {menu.map((item) => (
                        <li key={item.id}>
                            <strong>{item.name}</strong> – {formatPrice(item.price)}
                            {!item.isAvailable && " (sold out)"}{" "}
                            <button onClick={() => addToBasket(item.id)} disabled={!item.isAvailable}>
                                Add
                            </button>
                            {item.description && <p>{item.description}</p>}
                        </li>
                    ))}
                </ul>
            )}

            <h2>Your basket</h2>
            {basketLines.length === 0 ? (
                <p>Your basket is empty.</p>
            ) : (
                <>
                    <ul>
                        {basketLines.map(({ item, quantity }) => (
                            <li key={item.id}>
                                {item.name} × {quantity} – {formatPrice(item.price * quantity)}{" "}
                                <button onClick={() => removeFromBasket(item.id)}>−</button>
                                <button onClick={() => addToBasket(item.id)}>+</button>
                            </li>
                        ))}
                    </ul>
                    <p><strong>Total: {formatPrice(basketTotal)}</strong></p>
                    <button onClick={handlePlaceOrder} disabled={placing}>
                        {placing ? "Placing order..." : "Place order"}
                    </button>
                </>
            )}
            {orderError && <p>Couldn't place order: {orderError}</p>}
        </main>
    );
}