using TicketHub.Api.Contracts.Tickets;

namespace TicketHub.Tests.Tickets;

internal static class TicketTestData
{
    public static CreateTicketRequest CreateValidRequest()
    {
        return new CreateTicketRequest
        {
            Store = "Carrefour",
            PurchaseDate = new DateTime(2026, 7, 28),
            Items =
            [
                new CreateTicketItemRequest
                {
                    Name = "Milk",
                    Quantity = 2,
                    UnitPrice = 1.50m
                },
                new CreateTicketItemRequest
                {
                    Name = "Bread",
                    Quantity = 1,
                    UnitPrice = 2.20m
                }
            ]
        };
    }
    public static List<CreateTicketRequest> CreateValidRequests()
    {
        return
        [
            new CreateTicketRequest
            {
                Store = "Carrefour",
                PurchaseDate = new DateTime(2026, 7, 28),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Milk",
                        Quantity = 2,
                        UnitPrice = 1.50m
                    },
                    new CreateTicketItemRequest
                    {
                        Name = "Bread",
                        Quantity = 1,
                        UnitPrice = 2.20m
                    }
                ]
            },
            new CreateTicketRequest
            {
                Store = "Auchan",
                PurchaseDate = new DateTime(2026, 7, 29),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Eggs",
                        Quantity = 1,
                        UnitPrice = 3.50m
                    }
                ]
            },
            new CreateTicketRequest
            {
                Store = "Monoprix",
                PurchaseDate = new DateTime(2026, 7, 27),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Orange Juice",
                        Quantity = 2,
                        UnitPrice = 2.80m
                    },
                    new CreateTicketItemRequest
                    {
                        Name = "Yogurt",
                        Quantity = 4,
                        UnitPrice = 0.90m
                    }
                ]
            },
            new CreateTicketRequest
            {
                Store = "Lidl",
                PurchaseDate = new DateTime(2026, 7, 30),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Chicken",
                        Quantity = 1,
                        UnitPrice = 7.90m
                    },
                    new CreateTicketItemRequest
                    {
                        Name = "Rice",
                        Quantity = 2,
                        UnitPrice = 1.75m
                    }
                ]
            },
            new CreateTicketRequest
            {
                Store = "Intermarché",
                PurchaseDate = new DateTime(2026, 7, 26),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Pasta",
                        Quantity = 3,
                        UnitPrice = 1.20m
                    },
                    new CreateTicketItemRequest
                    {
                        Name = "Tomato Sauce",
                        Quantity = 2,
                        UnitPrice = 1.85m
                    }
                ]
            }
        ];
    }

    public static List<CreateTicketRequest> CreateValidRequestsSamePurchaseDate()
    {
        return
        [
            new CreateTicketRequest
            {
                Store = "Carrefour",
                PurchaseDate = new DateTime(2026, 7, 28),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Milk",
                        Quantity = 2,
                        UnitPrice = 1.50m
                    },
                    new CreateTicketItemRequest
                    {
                        Name = "Bread",
                        Quantity = 1,
                        UnitPrice = 2.20m
                    }
                ]
            },
            new CreateTicketRequest
            {
                Store = "Auchan",
                PurchaseDate = new DateTime(2026, 7, 28),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Eggs",
                        Quantity = 1,
                        UnitPrice = 3.50m
                    }
                ]
            },
            new CreateTicketRequest
            {
                Store = "Monoprix",
                PurchaseDate = new DateTime(2026, 7, 28),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Orange Juice",
                        Quantity = 2,
                        UnitPrice = 2.80m
                    },
                    new CreateTicketItemRequest
                    {
                        Name = "Yogurt",
                        Quantity = 4,
                        UnitPrice = 0.90m
                    }
                ]
            }
        ];
    }

    public static List<CreateTicketRequest> CreateRequestsForStoreFiltering()
    {
        return
        [
            new CreateTicketRequest
            {
                Store = "Carrefour",
                PurchaseDate = new DateTime(2026, 7, 28),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Milk",
                        Quantity = 2,
                        UnitPrice = 1.50m
                    },
                    new CreateTicketItemRequest
                    {
                        Name = "Bread",
                        Quantity = 1,
                        UnitPrice = 2.20m
                    }
                ]
            },
            new CreateTicketRequest
            {
                Store = "Carrefour Market",
                PurchaseDate = new DateTime(2026, 7, 30),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Eggs",
                        Quantity = 1,
                        UnitPrice = 3.50m
                    }
                ]
            },
            new CreateTicketRequest
            {
                Store = "Auchan",
                PurchaseDate = new DateTime(2026, 7, 29),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Orange Juice",
                        Quantity = 2,
                        UnitPrice = 2.80m
                    },
                    new CreateTicketItemRequest
                    {
                        Name = "Yogurt",
                        Quantity = 4,
                        UnitPrice = 0.90m
                    }
                ]
            }
        ];
    }

    public static List<CreateTicketRequest> CreateRequestsForCombinedFiltering()
    {
        return
        [
            new CreateTicketRequest
            {
                Store = "Carrefour",
                PurchaseDate = new DateTime(2026, 7, 28),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Milk",
                        Quantity = 2,
                        UnitPrice = 1.50m
                    },
                    new CreateTicketItemRequest
                    {
                        Name = "Bread",
                        Quantity = 1,
                        UnitPrice = 2.20m
                    }
                ]
            },
            new CreateTicketRequest
            {
                Store = "Carrefour Market",
                PurchaseDate = new DateTime(2026, 7, 27),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Eggs",
                        Quantity = 1,
                        UnitPrice = 3.50m
                    }
                ]
            },
            new CreateTicketRequest
            {
                Store = "Auchan",
                PurchaseDate = new DateTime(2026, 7, 29),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Orange Juice",
                        Quantity = 2,
                        UnitPrice = 2.80m
                    },
                    new CreateTicketItemRequest
                    {
                        Name = "Yogurt",
                        Quantity = 4,
                        UnitPrice = 0.90m
                    }
                ]
            },
            new CreateTicketRequest
            {
                Store = "Carrefour",
                PurchaseDate = new DateTime(2026, 7, 26),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Chicken",
                        Quantity = 1,
                        UnitPrice = 7.90m
                    },
                    new CreateTicketItemRequest
                    {
                        Name = "Rice",
                        Quantity = 2,
                        UnitPrice = 1.75m
                    }
                ]
            },
            new CreateTicketRequest
            {
                Store = "Carrefour Market",
                PurchaseDate = new DateTime(2026, 7, 30),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Pasta",
                        Quantity = 3,
                        UnitPrice = 1.20m
                    },
                    new CreateTicketItemRequest
                    {
                        Name = "Tomato Sauce",
                        Quantity = 2,
                        UnitPrice = 1.85m
                    }
                ]
            }
        ];
    }

    public static List<CreateTicketRequest> CreateRequestsForFiltedPagination()
    {
        return
        [
            new CreateTicketRequest
            {
                Store = "Carrefour",
                PurchaseDate = new DateTime(2026, 7, 28),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Milk",
                        Quantity = 2,
                        UnitPrice = 1.50m
                    },
                    new CreateTicketItemRequest
                    {
                        Name = "Bread",
                        Quantity = 1,
                        UnitPrice = 2.20m
                    }
                ]
            },
            new CreateTicketRequest
            {
                Store = "Carrefour Market",
                PurchaseDate = new DateTime(2026, 7, 27),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Eggs",
                        Quantity = 1,
                        UnitPrice = 3.50m
                    }
                ]
            },
            new CreateTicketRequest
            {
                Store = "Carrefour",
                PurchaseDate = new DateTime(2026, 7, 29),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Orange Juice",
                        Quantity = 2,
                        UnitPrice = 2.80m
                    },
                    new CreateTicketItemRequest
                    {
                        Name = "Yogurt",
                        Quantity = 4,
                        UnitPrice = 0.90m
                    }
                ]
            },
            new CreateTicketRequest
            {
                Store = "Carrefour",
                PurchaseDate = new DateTime(2026, 7, 26),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Chicken",
                        Quantity = 1,
                        UnitPrice = 7.90m
                    },
                    new CreateTicketItemRequest
                    {
                        Name = "Rice",
                        Quantity = 2,
                        UnitPrice = 1.75m
                    }
                ]
            },
            new CreateTicketRequest
            {
                Store = "Auchan",
                PurchaseDate = new DateTime(2026, 7, 30),
                Items =
                [
                    new CreateTicketItemRequest
                    {
                        Name = "Pasta",
                        Quantity = 3,
                        UnitPrice = 1.20m
                    },
                    new CreateTicketItemRequest
                    {
                        Name = "Tomato Sauce",
                        Quantity = 2,
                        UnitPrice = 1.85m
                    }
                ]
            }
        ];
    }
}