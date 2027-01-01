

import { DataOperators } from "./_enums/DataOperators";
import { MetaDataDto } from "../meta/MetaDataDto";
import { ConditionDto } from "./ConditionDto";

export interface BasicConditionDto extends ConditionDto {
    arg1: MetaDataDto;
    operator: DataOperators;
    arg2: MetaDataDto;
}
