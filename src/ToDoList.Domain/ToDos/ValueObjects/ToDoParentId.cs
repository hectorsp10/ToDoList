using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.Domain.ToDos.Exceptions;

namespace ToDoList.Domain.ToDos.ValueObjects
{
    public class ToDoParentId
    {
        public Guid? Value { get; } // es public porque es necesario leerlo desde fuera. Al tener solo getter, es inmutable desde fuera de la clase

        // Constructor privado (solo se podrá crear un ToDoId a través de los métodos públicos
        private ToDoParentId(Guid? value)
        {
            Value = value;
        }

        // Método para crear un ToDoId a partir de un Guid existente
        public static ToDoParentId SetGuid(Guid? guid)
        {
            if (guid == Guid.Empty)
            {
                throw new InvalidToDoException("ToDoParentId cannot be an empty guid.");
            }

            return new ToDoParentId(guid);
        }
    }
}
