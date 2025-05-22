import { useState } from "react";
import { useSubCategories } from "../hooks/useSubCategories";

function SubCategoryDropDown() {
  const { subCategories, loading, error } = useSubCategories();
  const [selected, setSelected] = useState<string>("");

  if (loading) return <p>Carregando subcategorias...</p>;
  if (error) return <p>Erro: {error}</p>;

  return (
    <div>
      <label htmlFor="subCategory">Subcategoria:</label>
      <select
        id="subCategory"
        value={selected}
        onChange={(e) => setSelected(e.target.value)}
      >
        <option value="">Selecione uma subcategoria</option>
        {subCategories.map((sub) => (
          <option key={sub.id} value={sub.id}>
            {sub.name}
          </option>
        ))}
      </select>
    </div>
  );
}
