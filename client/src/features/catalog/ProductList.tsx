import type { Product } from "../../app/model/product"
import { Grid } from "@mui/material"
import ProductCard from "./ProductCard"

type Props = {
  products: Product[]
}


export default function ProductList({ products }: Props) {
  return (
    <Grid container spacing={3}>
      {products.map(product => (
        <Grid key={product.id} size={3} sx={{ display: 'flex', key: product.id }}>
          <ProductCard product={product} />
        </Grid>
      ))}
    </Grid>
  )
}