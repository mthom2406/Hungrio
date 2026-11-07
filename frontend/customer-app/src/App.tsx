import { useEffect, useState } from "react";
import { getRestaurants, type Restaurant } from "./api";

function App() {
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
    return <p>Loading restaurants…</p>;
  }

  if (error) {
    return <p>Something went wrong: {error}</p>;
  }

  return (
      <main>
        <h1>Hungrio</h1>
        <ul>
          {restaurants.map((restaurant) => (
              <li key={restaurant.id}>
                <strong>{restaurant.name}</strong> · {restaurant.cuisine} · {restaurant.address}{" "}
                {restaurant.isOpen ? "🟢 Open" : "🔴 Closed"}
              </li>
          ))}
        </ul>
      </main>
  );
}

export default App;