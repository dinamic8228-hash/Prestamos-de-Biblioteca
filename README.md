# Biblioteca - Préstamos
Nombre: Raudy Muñoz

Matrícula: 2024-3943

Carrera: Ingeniería de Software

Materia: Programación Básica

Profesor: Gamalier Reyes del Carmen

Soy estudiante de Ingeniería de Software y este fue mi examen final de la materia. Hice un programa sencillo en C# con Windows Forms para registrar el préstamo de un libro en la biblioteca y cobrar la mora si se entrega tarde.

Para usarlo se escribe el estudiante, el código del libro, el título, la fecha del préstamo y los días. Al darle a Prestar, el programa calcula la fecha límite y bloquea los datos. Al devolver el libro se pone la fecha de devolución y se le da a Devolver. El programa calcula los días de retraso y la mora, y desbloquea los campos para el siguiente préstamo.

Datos de entrada: el estudiante, el código del libro de 4 dígitos, el título, la fecha del préstamo, los días de 1 a 15 y la fecha de devolución.
Proceso: primero se revisan los datos con el ErrorProvider. Después se calcula la fecha límite sumando los días a la fecha del préstamo. Al devolver se restan las fechas para sacar los días de retraso y la mora es de RD$25 por cada día de retraso. Esa mora se va sumando al total.
Salida: la fecha límite y el retraso con la mora se ven en las etiquetas. También salen mensajes si hay un error, si no hay préstamo, si hay retraso, para confirmar la devolución y para salir, y un mensaje con los días de retraso y la mora a pagar.

Caso de prueba: Marta Lopez, código 1001, libro Logica, fecha 01/12/2026, 3 días, devuelto el 08/12/2026. La fecha límite es el 04/12/2026, el retraso es de 4 días y la mora es de RD$100.00.

# Capturas
![imagen alt](https://github.com/dinamic8228-hash/-Flujo-de-control-parte-3/blob/7a0dd16e9041efc0713ee4f103591f2110a7ad32/imagen_2026-12-10_231952424.png)

![imagen alt](https://github.com/dinamic8228-hash/-Flujo-de-control-parte-3/blob/7a0dd16e9041efc0713ee4f103591f2110a7ad32/imagen_2026-12-10_232006367.png)

![imagen alt](https://github.com/dinamic8228-hash/-Flujo-de-control-parte-3/blob/7a0dd16e9041efc0713ee4f103591f2110a7ad32/imagen_2026-12-10_232018352.png)

![imagen alt](https://github.com/dinamic8228-hash/-Flujo-de-control-parte-3/blob/7a0dd16e9041efc0713ee4f103591f2110a7ad32/imagen_2026-12-10_232030987.png)

![imagen alt](https://github.com/dinamic8228-hash/-Flujo-de-control-parte-3/blob/7a0dd16e9041efc0713ee4f103591f2110a7ad32/imagen_2026-12-10_232040079.png)

![imagen alt](https://github.com/dinamic8228-hash/-Flujo-de-control-parte-3/blob/7a0dd16e9041efc0713ee4f103591f2110a7ad32/imagen_2026-12-10_232048991.png)

![imagen alt](https://github.com/dinamic8228-hash/-Flujo-de-control-parte-3/blob/7a0dd16e9041efc0713ee4f103591f2110a7ad32/imagen_2026-12-10_232057117.png)

