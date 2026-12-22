namespace Domain
{
    public enum UserRole
    {
        CUSTOMER,
        ADMINISTRATOR
    }

    public enum OrderStatus
    {
        NEW,
        PAID,
        SHIPPED,
        DELIVERED,
        CANCELLED
    }

    public enum PotMaterial
    {
        CERAMIC,
        PLASTIC,
        TERRACOTTA,
        CONCRETE
    }

    public enum LightRequirement
    {
        SHADOW,
        PARTIAL_SHADE,
        BRIGHT_LIGHT
    }
}