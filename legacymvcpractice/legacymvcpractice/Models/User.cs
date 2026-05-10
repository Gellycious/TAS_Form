using System;

namespace legacymvcpractice.Models
{
    public class User
    {
        // These MUST be public and spelled exactly like this
        public string Username { get; set; }
        public string Role { get; set; }
        public string LastLogin { get; set; }
    }
}