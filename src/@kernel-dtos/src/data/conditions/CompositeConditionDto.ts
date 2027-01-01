
import { BdoCompositeConditionKind } from "./_enums/BdoCompositeConditionKind";
import { ConditionDto } from "./ConditionDto";

export interface CompositeConditionDto extends ConditionDto {
    compositionKind: BdoCompositeConditionKind;
    children: ConditionDto[];
}
