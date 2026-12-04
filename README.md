# 🔢 Counting Sort — Windows Forms

> *«Ordenar contando, no comparando»*

Programa de escritorio en **C# (.NET 10, Windows Forms)** para aprender cómo funciona el algoritmo **Counting Sort**. Tú escribes (o generas) una lista, el programa la ordena y te enseña cada paso: cómo se cuenta, cómo se acumula y dónde cae cada elemento. Además trae un **benchmark** para ver qué tan rápido es frente a otros algoritmos.

**Autora:** Celeste Anyelique Garza Mauricio

---

## ✨ Qué puedes hacer con él

- Ordenar **números enteros, palabras, letras o una mezcla de todo**, de menor a mayor o al revés.
- Ver el **proceso en 6 pasos**, la **tabla de conteos** y el **resultado final**.
- Generar listas aleatorias que **siempre incluyen valores repetidos**, que es donde Counting Sort luce.
- Comparar el rendimiento con **Array.Sort, LINQ OrderBy, Merge Sort, Quick Sort e Insertion Sort**, con tabla, gráfica y exportación a CSV.

## 📊 Resultados

Tiempo en **milisegundos** (mediana de 5 repeticiones). Datos aleatorios entre 0 y 1000, semilla fija `12345`, mismos datos para todos los algoritmos. En **negritas**, el más rápido de cada fila.

| n | Counting Sort | Array.Sort | Quick Sort | Merge Sort | LINQ OrderBy | Insertion Sort |
|---:|---:|---:|---:|---:|---:|---:|
| 100 | 0.006 | **0.001** | **0.001** | 0.002 | 0.007 | 0.002 |
| 1 000 | **0.012** | 0.027 | 0.047 | 0.065 | 0.139 | 0.185 |
| 10 000 | **0.063** | 0.534 | 0.595 | 0.856 | 1.984 | 18.361 |
| 100 000 | **0.565** | 5.441 | 5.524 | 9.325 | 23.609 | omitido |

**Conclusiones**

- Con 100 elementos casi no hay diferencia: todos tardan una fracción de milisegundo.
- Desde 1 000 elementos Counting Sort gana, y con 100 000 es unas **10 veces más rápido** que `Array.Sort` y unas **40 veces** más que `LINQ OrderBy`.
- Insertion Sort crece de forma cuadrática, por eso se omite a partir de 50 000 elementos.
- La ventaja existe porque aquí el rango de valores (1 001) es pequeño frente a la cantidad de datos. Si el rango fuera enorme, Counting Sort perdería su ventaja.

> ⚠️ **Sobre estas cifras:** se midieron con el mismo código del proyecto en consola, con **.NET 8 sobre Linux (1 núcleo, Xeon 2.1 GHz)**. En tu computadora saldrán otros tiempos absolutos, pero el orden entre algoritmos se mantiene. Para cifras propias, ejecuta el benchmark en Release y usa **EXPORTAR CSV**.

## 🕹️ Cómo se usa

1. **Escribe** los elementos en el cuadro, separados por coma, espacio, punto y coma o salto de línea (por ejemplo `5, 3, 8 3 1;5`). O bien elige la **cantidad**, el **tipo de dato** y presiona **GENERA ELEMENTOS DE FORMA ALEATORIA**.
2. Para enteros y mixto, ajusta el **rango** (`Desde` / `Hasta`, por defecto 1 a 100).
3. Elige **ASCENDENTE** o **DESCENDENTE**.
4. Presiona **ORDENAR**. Verás el proceso, la tabla de conteos y el resultado. Si cambias el orden después, el programa **vuelve a ordenar solo**.
5. **LIMPIAR** borra todo y deja los valores iniciales.
6. **COMPARAR RENDIMIENTO (BENCHMARK)** abre la ventana de mediciones.

### Qué hace el generador aleatorio

Toma un grupo pequeño de valores distintos (cerca de `n / 2.5`, siempre menos que `n`) y rellena la lista repitiéndolos. Las palabras salen de `manzana, pera, uva, sandía, naranja, fresa, kiwi, mango, cereza, piña`; las letras, de la A a la Z; y en modo mixto se combinan los tres tipos.

---

## 🧠 Cómo funciona por dentro

Counting Sort **no compara** elementos entre sí. Cuenta cuántas veces aparece cada valor y con eso calcula la posición final de cada uno.

| Propiedad | Valor |
|---|---|
| Complejidad | O(n + k), con *k* = tamaño del rango de valores |
| Estable | Sí: los iguales conservan su orden original |
| Mejor cuando | Hay muchos datos y pocos valores distintos |
| Punto débil | Rangos enormes gastan memoria y tiempo |

Ejemplo real con la lista `4, 2, 2, 8, 3, 3, 1` (ascendente):

| Valor | Conteo | Acumulado | Posiciones finales |
|:---:|:---:|:---:|:---:|
| 1 | 1 | 1 | 1 |
| 2 | 2 | 3 | 2, 3 |
| 3 | 2 | 5 | 4, 5 |
| 4 | 1 | 6 | 6 |
| 5, 6, 7 | 0 | 6 | — |
| 8 | 1 | 7 | 7 |

Resultado: `1, 2, 2, 3, 3, 4, 8`

El programa muestra exactamente esto en su cuadro **PROCESO**:

| Paso | Qué ocurre |
|---|---|
| 1 | Se muestra la lista original (y se avisa si un número se normalizó, como `007` → `7`). |
| 2 | Se calcula el mínimo, el máximo y el tamaño `k` del arreglo de conteo. |
| 3 | Se recorre la lista contando cada valor. |
| 4 | Se suman los conteos para obtener el conteo acumulado. |
| 5 | Se colocan los elementos **de derecha a izquierda** usando el acumulado (así es estable). |
| 6 | Se muestra la lista ordenada. |

<details>
<summary>Ver la salida completa de ejemplo</summary>

```
PASO 1: Lista original (n = 7)
  4, 2, 2, 8, 3, 3, 1

PASO 2: Determinar el rango de valores
  Mínimo = 1, Máximo = 8  ->  tamaño del arreglo de conteo k = 8

PASO 3: Contar cuántas veces aparece cada elemento
  Leo 4  ->  conteo[4] = 1
  Leo 2  ->  conteo[2] = 1
  Leo 2  ->  conteo[2] = 2
  Leo 8  ->  conteo[8] = 1
  Leo 3  ->  conteo[3] = 1
  Leo 3  ->  conteo[3] = 2
  Leo 1  ->  conteo[1] = 1
  Conteo final: 1:1, 2:2, 3:2, 4:1, 5:0, 6:0, 7:0, 8:1

PASO 4: Conteo acumulado (suma de los conteos hasta cada valor)
  acum[1] = 0 + 1 = 1
  acum[2] = 1 + 2 = 3
  acum[3] = 3 + 2 = 5
  acum[4] = 5 + 1 = 6
  acum[5] = 6 + 0 = 6
  acum[6] = 6 + 0 = 6
  acum[7] = 6 + 0 = 6
  acum[8] = 6 + 1 = 7

PASO 5: Colocar cada elemento en su posición (de derecha a izquierda)
  1  ->  posición 1  (acum[1] baja a 0)   Salida: [1, _, _, _, _, _, _]
  3  ->  posición 5  (acum[3] baja a 4)   Salida: [1, _, _, _, 3, _, _]
  3  ->  posición 4  (acum[3] baja a 3)   Salida: [1, _, _, 3, 3, _, _]
  8  ->  posición 7  (acum[8] baja a 6)   Salida: [1, _, _, 3, 3, _, 8]
  2  ->  posición 3  (acum[2] baja a 2)   Salida: [1, _, 2, 3, 3, _, 8]
  2  ->  posición 2  (acum[2] baja a 1)   Salida: [1, 2, 2, 3, 3, _, 8]
  4  ->  posición 6  (acum[4] baja a 5)   Salida: [1, 2, 2, 3, 3, 4, 8]

PASO 6: Resultado ascendente
  1, 2, 2, 3, 3, 4, 8
```

</details>

### Detalles que conviene saber

- **Orden en listas mezcladas:** primero los números (por valor) y después el texto (orden ordinal). Así `10` va después de `9`, sin depender del idioma del sistema.
- **Solo enteros:** los decimales se rechazan. Un entero que cabe en un `decimal` (±7.9 × 10²⁸) se trata como número; si no cabe, como texto.
- **Punto y coma:** el punto siempre es decimal y la coma siempre separa elementos (`3,5` son dos elementos: `3` y `5`).
- **Rangos grandes o texto:** solo se ordenan los valores **distintos**; los elementos los coloca siempre el conteo acumulado, nunca `OrderBy`.

---

## ⏱️ El benchmark

| Ajuste | Valor inicial | Límite |
|---|---|---|
| Tamaños (n) | `100, 1000, 10000, 100000` | 1 a 10 000 000 |
| Repeticiones | 5 | 1 a 100 |
| Valor mínimo / máximo | 0 / 1000 | −1 000 000 a 1 000 000 |
| Algoritmos | todos | los que elijas |

**Para que la comparación sea justa:**

- Todos los algoritmos reciben **los mismos datos**.
- Hay un **calentamiento** previo, para que la compilación JIT no afecte los tiempos.
- Solo se cronometra la llamada a `Sort`.
- Se reporta la **mediana**, que aguanta mejor los valores atípicos.
- Cada resultado se **verifica** contra un ordenamiento de referencia: si un algoritmo es rápido pero se equivoca, se marca como *resultado incorrecto*.

Se puede **cancelar** en cualquier momento y se muestran los resultados parciales. La gráfica admite escala **lineal o logarítmica**, y el CSV exportado trae `Algorithm, Size, Status, MedianMs, MeanMs, MinMs`.

### ➕ Agregar tu propio algoritmo

Crea una clase pública con constructor sin parámetros que implemente `ISortAlgorithm`. Se descubre sola y aparece en la lista, la tabla y la gráfica.

```csharp
namespace CountingSortAPP1.Benchmarking
{
    public sealed class MiAlgoritmo : ISortAlgorithm
    {
        public string Name => "Mi Algoritmo";
        public int? MaxRecommendedSize => null;   // null = sin límite
        public void Sort(int[] data)
        {
            // ordena 'data' de forma ascendente, en el mismo arreglo
        }
    }
}
```

---

## 🛡️ Validaciones

| Si ocurre esto… | El programa avisa… |
|---|---|
| No hay elementos | «Por favor, ingrese elementos para ordenar.» |
| No se eligió orden | «Por favor, seleccione un orden (Ascendente o Descendente).» |
| Solo hay separadores (`,,,`) | «No se encontró ningún elemento…» |
| Hay más de 1000 elementos | «Hay demasiados elementos (N). El máximo es 1000.» |
| Hay decimales (`3.5`) | «Este programa no acepta números decimales…» |
| La cantidad aleatoria no está entre 1 y 1000 | «Por favor, ingrese una cantidad válida de elementos (1 a 1000).» |
| `Desde` es mayor que `Hasta` | «El rango no es válido…» |


La lógica (`CountingSortEngine`, `BenchmarkRunner`) **no depende de ningún control**, así que se puede probar o reutilizar por separado. Las ventanas usan `TableLayoutPanel`, `FlowLayoutPanel`, `SplitContainer` y `Dock`, sin tamaños fijos en píxeles.

---

## 👩‍💻 Autora

**Celeste Anyelique Garza Mauricio**
