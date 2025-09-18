
---

# 📌 Apuntes Unity – Animaciones, Prefabs y Física

## 🎞 Crear una animación

1. **Seleccionar imágenes para la animación**
    
    - Haz clic en la primera imagen, mantén **Shift** y haz clic en la última.
        
    - Así seleccionas todas las imágenes del sprite.
        
    - ![[Pasted image 20250917092216.png]]
        
2. **Crear la animación**
    
    - Crea el archivo de animación (`.anim`) desde las imágenes seleccionadas.
        
    - ![[Pasted image 20250917091353.png]]
        
3. **Configurar el bucle**
    
    - Haz **doble clic** en la animación.
        
    - Marca la opción **Loop** para que se repita de forma infinita.
        
    - ![[Pasted image 20250917092410.png]]
        
4. **Editar propiedades de la animación**
    
    - Haz clic en la animación y selecciona el objeto (ej. el conejo).
        
    - Puedes modificar propiedades como posición, escala, rotación, etc.
        
    - ![[Pasted image 20250917093645.png]]
        
5. **Añadir transformación de posición**
    
    - Agrega la propiedad **Position** al conejo.
        
    - Selecciona en la línea de tiempo el instante deseado → **clic derecho → Add Key**.
        
    - Modifica, por ejemplo, la posición **X**.
        
    - ![[Pasted image 20250917094407.png]] ![[Pasted image 20250917094211.png]]
        
    
    > 💡 Puedes cambiar la posición en medio de la secuencia y Unity interpolará automáticamente los valores intermedios.
    
6. **Propiedad de sprite: Flip X**
    
    - Sirve para que el sprite se voltee horizontalmente.
        
    - Selecciona el momento en la línea de tiempo y activa **Flip X**.
        
    - ![[Pasted image 20250917094744.png]]
        
7. **Ejemplo extra: el sol**
    
    - Puedes hacer que un objeto (ej. el sol) **gire** y **cambie de color** en la animación.
        

---

## ⚙ Solución de errores al abrir proyectos en Unity

- Si un proyecto no abre correctamente:
    
    1. Ve a la carpeta de Unity:  
        `C:\Program Files\Unity\Hub\Editor\6000.1.3f1\Editor`
        
    2. Abre una terminal (`cmd`).
        
    3. Ejecuta:
        
        ```
        Unity.exe -force-glcore
        ```
        

---

## 📦 Prefabs

- Un **GameObject** es cualquier objeto que tenemos en la escena.
    
- Un **Prefab** es una plantilla de un objeto, reutilizable en el proyecto.
    

### Crear un prefab

- Arrastra un objeto desde la jerarquía hasta la carpeta **Assets**.
    
- El objeto se mostrará en **azul** en la jerarquía.
    
- ![[Pasted image 20250918091320.png]]
    

### Modificar un prefab

- Si editas un prefab en la escena, aparece con un **icono azul** a la izquierda.
    
- Para aplicar esos cambios a todos los objetos basados en el prefab, usa la opción **Override**.
    
- ![[Pasted image 20250918091949.png]] ![[Pasted image 20250918092203.png]]
    

---

## 🏷 Agrupar objetos con Tags

- Selecciona un objeto → en el inspector, añade una **Tag**.
    
- ![[Pasted image 20250918091552.png]]
    
- También puedes **crear tus propias etiquetas**.
    
- ![[Pasted image 20250918091657.png]]
    

---

## ⚡ Física en Unity

### Rigidbody

- Componente que añade propiedades físicas a un objeto:
    
    - **Masa** (peso).
        
    - **Gravedad** (se puede modificar en _Edit → Project Settings → Physics_).
        
- ![[Pasted image 20250918092816.png]] ![[Pasted image 20250918092914.png]]
    
- **Linear Damping**: controla la velocidad con la que se reduce el movimiento, simulando resistencia del aire o fricción.
    
- ![[Pasted image 20250918094155.png]]
    
- **Freeze Position / Rotation**: permite bloquear el movimiento o rotación en determinados ejes.
    
- ![[Pasted image 20250918094453.png]]
    

---

### Colliders

- **Sphere Collider**: define el área de colisión de un objeto esférico.
    
- Puedes ajustar el tamaño y la posición del collider.
    
- ![[Pasted image 20250918094839.png]] ![[Pasted image 20250918095058.png]]
    
- También puedes personalizar cómo interactúan las colisiones entre capas desde:  
    _Edit → Project Settings → Physics Settings_.
    
- ![[Pasted image 20250918095838.png]]
    

---


