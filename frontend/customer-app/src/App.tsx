import { Route, Routes } from "react-router";
import RestaurantList from "./pages/RestaurantList";
import MenuPage from "./pages/MenuPage.tsx";
import OrderPage from "./pages/OrderPage";

export default function App() {
    return (
        <Routes>
            <Route path="/" element={<RestaurantList />} />
            <Route path="/restaurants/:restaurantId" element={<MenuPage />} />
            <Route path="/orders/:orderId" element={<OrderPage />} />
        </Routes>
    );
}