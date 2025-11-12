# Database Design (Representation)

This is a suggested table design to store members and premium calculation records. No scripts provided, only a conceptual representation.

Tables:

1) Members
- MemberId (PK, uniqueidentifier)
- Name (nvarchar(200), not null)
- DateOfBirth (date, not null)
- AgeNextBirthday (int, not null)
- UsualOccupation (nvarchar(100), not null)
- OccupationRating (nvarchar(50), not null)

2) PremiumCalculations
- CalculationId (PK, uniqueidentifier)
- MemberId (FK -> Members.MemberId, nullable)
- DeathSumInsured (decimal(18,2), not null)
- OccupationFactor (decimal(9,4), not null)
- AgeAtCalculation (int, not null)
- MonthlyPremium (decimal(18,2), not null)
- AnnualPremium (decimal(18,2), not null)
- CalculatedAt (datetimeoffset, not null)
- Notes (nvarchar(1000), null)

Indexes
- IX_PremiumCalculations_MemberId (MemberId)
- IX_Members_OccupationRating (OccupationRating)

Notes
- `OccupationRating` is stored to keep historical calculation integrity in case rating factors change later.
- `OccupationFactor` stores the numeric factor used.
- This design supports linking a calculation to a member but also allows ad-hoc calculations by leaving `MemberId` null.

ER diagram (textual):

Members (1) --- (0..*) PremiumCalculations

Field types and column sizes are suggestions—adjust to fit your RDBMS and localization needs.
