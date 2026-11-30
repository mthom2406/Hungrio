import { useEffect, useState } from "react";
import { Link, useParams } from "react-router";
import { getOrder, type Order } from "../api";

const formatPrice = (price: number) =>
    new Intl.NumberFormat("en-GB", { style: "currency", currency: "GBP" }).format(price);

const STEPS = ["Placed", "Accepted", "Preparing", "ReadyForPickup", "PickedUp", "Delivered"];

const STEP_LABELS: Record<string, string> = {
    Placed: "Order placed",
    Accepted: "Restaurant accepted your order",
    Preparing: "Being prepared",
    ReadyForPickup: "Ready for pickup",
    PickedUp: "Out for delivery",
    Delivered: "Delivered",
};

export default function OrderPage() {
    const { orderId } = useParams();
    const [order, setOrder] = useState<Order | null>(null);
    const [error, setError] = useState<string | null>(null);

    const isFinished = order?.status === "Delivered" || order?.status === "Cancelled";

    useEffect(() => {
        if (!orderId || isFinished) return;

        let stopped = false;

        function load() {
            getOrder(orderId!)
                .then((data) => {
                    if (!stopped) {
                        setOrder(data);
                        setError(null);
                    }
                })
                .catch((e: Error) => {
                    if (!stopped) setError(e.message);
                });
        }

        load();
        const timer = setInterval(load, 3000);

        return () => {
            stopped = true;
            clearInterval(timer);
        };
    }, [orderId, isFinished]);

    if (error && !order) {
        return (
            <main>
                <p>Couldn't load this order: {error}</p>
                <Link to="/">← Back to restaurants</Link>
            </main>
        );
    }

    if (!order) {
        return <p>Loading order...</p>;
    }

    const currentStep = STEPS.indexOf(order.status);

    return (
        <main>
            <h1>Your order</h1>
            <p>Order number: {order.id}</p>

            {order.status === "Cancelled" ? (
                <p><strong>This order was cancelled.</strong></p>
            ) : (
                <ol>
                    {STEPS.map((step, index) => (
                        <li key={step}>
                            {index < currentStep ? "✅" : index === currentStep ? "👉" : "⬜"}{" "}
                            {STEP_LABELS[step]}
                        </li>
                    ))}
                </ol>
            )}

            <h2>Items</h2>
            <ul>
                {order.items.map((item) => (
                    <li key={item.id}>
                        {item.name} × {item.quantity} – {formatPrice(item.unitPrice * item.quantity)}
                    </li>
                ))}
            </ul>
            <p><strong>Total: {formatPrice(order.total)}</strong></p>

            {error && <p>Having trouble refreshing: {error}</p>}
            <Link to="/">← Back to restaurants</Link>
        </main>
    );
}